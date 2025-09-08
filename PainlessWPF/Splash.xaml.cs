using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PainlessApp
{
    /// <summary>
    /// Interaction logic for Splash.xaml
    /// </summary>
    public partial class Splash : Window
    {
        public Splash()
        {
            InitializeComponent();
            this.Loaded += Spash_Loaded;
        }

        private async void Spash_Loaded(object sender, RoutedEventArgs e)
        {
            await Task.Delay(500);
            SetProgress(10, "Initializing Application...");
            await Connect(true);
        }



        public async Task Connect(bool firstCall = false)
        { 
            App.Current?.LoadProperties();
            HubConnection socket = App.Current?.socket;
            // cleanup previous connection
            if (socket != null && socket.State == HubConnectionState.Connected)
            { 
                await socket.StopAsync();
            }
            if (socket != null)
            {
                await socket.DisposeAsync();
            }
            // new hubconnection builder
            socket = new HubConnectionBuilder()
                //.WithUrl("https://" + (firstCall ? App.Current.API_URL : App.Current.Properties["Server"]) + "/socket")
                .WithUrl("https://api.painless.events/socket")
                .WithAutomaticReconnect(new AlwaysRetryPolicy())
                //.AddMessagePackProtocol()
                .Build();
            try 
            { 
                SetProgress(firstCall ? 20 : 60, "Connecting to SignalR Hub...");
                await socket.StartAsync();
                SetProgress(firstCall ? 30 : 70, "Connected to SignalR Hub...");
                socket.On("DeviceInitResponse", async (int error, int Id, string Guid, int Pin, int AccountId, int EventId, string Server, string Token) =>
                {
                    SetProgress(firstCall ? 40 : 80, "Received Response from Server...");
                    if (error == 2)
                    {
                        SetProgress(100, "Please update this Application to the latest version.");
                        return;
                    }
                    App.Current.Properties["IsNew"] = (error == 1 ? "true" : "false");
                    App.Current.Properties["Id"] = Id.ToString();
                    App.Current.Properties["Guid"] = Guid;
                    App.Current.Properties["Pin"] = Pin.ToString();
                    if (error == 1 || EventId == 0)
                    {
                        // new record added to DB
                        App.Current.Properties["AccountId"] = "0";
                        App.Current.Properties["EventId"] = "0";
                        App.Current.Properties["Token"] = "";
                        App.Current.Properties["Server"] = App.Current.API_URL;
                        App.Current.SaveProperties();
                        SetProgress(50, "Setup a new device under Admin -> Devices with PIN " + Pin);
                    }
                    else 
                    {
                        // record existed in DB
                        App.Current.Properties["AccountId"] = AccountId.ToString();
                        App.Current.Properties["EventId"] = EventId.ToString();
                        App.Current.Properties["Token"] = Token;
                        App.Current.Properties["Server"] = Server;
                        App.Current.SaveProperties();
                        if (firstCall == true)
                            await Connect(false);
                        else
                        { 
                            SetProgress(100, "Connected to SignalR Hub at " + Server);
                            //open main window
                            await Dispatcher.BeginInvoke((Action)(() =>
                            {
                                MainWindow mainWindow = new MainWindow();
                                mainWindow.Show();
                                this.Close();
                            }));
                        }
                    }

                });


                await socket.InvokeAsync("DeviceInit", App.Current?.Properties["Guid"] ?? "", App.Current?.version ?? 0);
            }
            catch (Exception ex)
            {
                SetProgress(100, "Failed to connect to SignalR Hub " + ex.ToString());
                //System.Diagnostics.Debug.WriteLine("########## ERROR: " + ex.ToString());
            }

        }








        public void SetProgress(double progress, string message)
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                LoadProgress.Value = progress;
                LoadText.Text = message;
            }));
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}
