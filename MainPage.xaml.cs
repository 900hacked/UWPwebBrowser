using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage.Streams;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace Assignment5
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        int count = 1;
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            count++;
            PivotItem newtab = new PivotItem()
            {
                Header = "Tab" + count
            };
            WebView newview = new WebView()
            {
                Source = new Uri("https://www.bing.com")
            };
            newtab.Content = newview;
            mainTab.Items.Add(newtab);
            mainTab.SelectedItem = newtab;

            updatePreviews();
        }

        private async void updatePreviews()
        {
            mainThumbNail.Children.Clear();

            foreach (PivotItem item in mainTab.Items)
            {
                if (item.Content is WebView browserview)
                {
                    var stream = new InMemoryRandomAccessStream();
                    await browserview.CapturePreviewToStreamAsync(stream);

                    BitmapImage imagetocapture = new BitmapImage();
                    stream.Seek(0);
                    await imagetocapture.SetSourceAsync(stream);

                    Image Imagecontrol = new Image()
                    {
                        Source = imagetocapture,
                        Width = 200,
                        Height = 100,
                        Margin = new Thickness(6)
                    };

                    mainThumbNail.Children.Add(Imagecontrol);
                }
            }
        }
    }
}
