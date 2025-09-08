using Microsoft.AspNetCore.SignalR.Client;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.IsolatedStorage;
using System.Windows;

namespace PainlessApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        public int version = 1;
        public string fileName = "App.data";
        public HubConnection socket = null;
        public string API_URL = "api.painless.events";
        public static new App? Current => Application.Current as App;


        public App()
        {
            Properties["IsNew"] = "true";
            Properties["Id"] = "0";
            Properties["Guid"] = "";
            Properties["AccountId"] = "0";
            Properties["EventId"] = "0";
            Properties["Token"] = "";
            Properties["Server"] = API_URL;
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            // Goto Splash Window First
            var SplashScreen = new PainlessApp.Splash();
            SplashScreen.Show();
        }


        // Load the properties from the isolated storage
        public void LoadProperties()
        {
            IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForDomain();
            try 
            { 
                if (storage.FileExists(fileName))
                {
                    using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream(fileName, System.IO.FileMode.Open, storage))
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            while (!reader.EndOfStream)
                            {
                                string[] keyValue = reader.ReadLine().Split(new char[] { ',' });
                                if (keyValue.Length == 2)
                                {
                                    Properties[keyValue[0]] = keyValue[1];
                                }
                            }
                        }
                    }
                }
            }
            catch (DirectoryNotFoundException) { }
            catch (FileNotFoundException) { }
            catch (IsolatedStorageException) { }
        }


        // Save the properties to the isolated storage
        public void SaveProperties()
        {
            IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForDomain();
            try
            {
                using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream(fileName, System.IO.FileMode.Create, storage))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        foreach (string key in Properties.Keys)
                        {
                            writer.WriteLine(key + "," + Properties[key]);
                        }
                    }
                }
            }
            catch (IsolatedStorageException) { }
        }




    }


    public sealed class AlwaysRetryPolicy : IRetryPolicy
    {
        public TimeSpan? NextRetryDelay(RetryContext retryContext)
        {
            return TimeSpan.FromSeconds(new Random().Next(5,20));
        }
    }



}
