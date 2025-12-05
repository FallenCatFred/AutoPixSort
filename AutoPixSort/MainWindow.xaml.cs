using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace AutoPixSort
{
    public partial class MainWindow : Window
    {
        private string? sourcePath;
        private string? videoTargetPath;
        private string? imageTargetPath;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnSelectSource_Click(object sender, RoutedEventArgs e)
        {
            sourcePath = SelectFolder("選擇來源資料夾");
        }

        private void BtnSelectVideo_Click(object sender, RoutedEventArgs e)
        {
            videoTargetPath = SelectFolder("選擇影片儲存資料夾");
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            imageTargetPath = SelectFolder("選擇圖片儲存資料夾");
        }

        private string? SelectFolder(string description)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = description,
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                System.Windows.MessageBox.Show($"選取：{dialog.SelectedPath}");
                return dialog.SelectedPath;
            }

            return null;
        }

        private async void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) ||
                string.IsNullOrWhiteSpace(videoTargetPath) ||
                string.IsNullOrWhiteSpace(imageTargetPath))
            {
                System.Windows.MessageBox.Show("請先設定所有資料夾！", "提醒", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnStart.IsEnabled = false;
            TxtStatus.Text = "處理中...";
            TxtETA.Text = "";
            ProgressBar.Value = 0;

            var mover = new MediaMoverWithProgress();
            var startTime = DateTime.Now;

            var progress = new Progress<(int percent, string currentFile, int index, int total, long processedBytes, long totalBytes)>(report =>
            {
                ProgressBar.Value = report.percent;
                TxtStatus.Text = $"進度 {report.percent}% - {Path.GetFileName(report.currentFile)}";

                var elapsed = DateTime.Now - startTime;

                if (report.processedBytes > 0 && elapsed.TotalSeconds > 0.1)
                {
                    double speed = report.processedBytes / elapsed.TotalSeconds; // byte/sec
                    long remaining = report.totalBytes - report.processedBytes;
                    double remainingSeconds = remaining / speed;
                    TimeSpan eta = TimeSpan.FromSeconds(remainingSeconds);
                    TxtETA.Text = $"預估剩餘時間：約 {eta.Minutes} 分 {eta.Seconds} 秒";
                }
            });

            await Task.Run(() =>
            {
                mover.MoveMediaWithETA(sourcePath, imageTargetPath, videoTargetPath, progress);
            });

            var totalTime = DateTime.Now - startTime;
            TxtStatus.Text = $"✅ 整理完成，共花費 {totalTime.Minutes} 分 {totalTime.Seconds} 秒";
            TxtETA.Text = "";
            BtnStart.IsEnabled = true;
        }
    }
}
