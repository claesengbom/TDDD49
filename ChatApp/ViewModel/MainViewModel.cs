using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ChatApp.Model;
using ChatApp.View;
using ChatApp.ViewModel;
using ChatApp.View.Command;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Media;
using System.Xml.Linq;

namespace ChatApp.ViewModel
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> InfoMessages { get; set; }
        public ObservableCollection<Message> ChatMessages { get; set; }
        public ObservableCollection<Message> HistoryChatMessages { get; set; }
        public ObservableCollection<History> HistoryChats { get; set; }
        private History? selectedHistory;
        private string currentChatPath = "";

        private ICommand host;
        private ICommand connect;
        private ICommand disconnect;
        private ICommand accept;
        private ICommand decline;
        private ICommand send;
        private ICommand buzz;
        private ICommand history;
        private NetworkManager NetworkManager { get; set; }
        public ConnectWindow connectWindow;
        public ChatWindow chatWindow;
        public HistoryWindow historyWindow;

        public string Name { get; set; }
        private string connectedTo {  get; set; }
        public string Port { get; set; }
        public string IP { get; set; }
        public string Message { get; set; }
        private string historyName { get; set; }

        public MainViewModel(NetworkManager networkManager)
        {
            NetworkManager = networkManager;
            networkManager.PropertyChanged += NetworkPropertyChanged;
            InfoMessages = new ObservableCollection<string>();
            ChatMessages = new ObservableCollection<Message>();
            HistoryChats = new ObservableCollection<History>();
            HistoryChatMessages = new ObservableCollection<Message>();

            Name = "";
            Port = "3000";
            IP = "127.0.0.1";
        }

        /**********
        *** SUBSCRIPTIONS
        **********/


        public string ConnectedTo
        {
            get => connectedTo;
            set
            {
                connectedTo = value;
                OnPropertyChanged();
            }
        }
        public string HistoryName
        {
            get => historyName;
            set
            {
                historyName = value;
                OnPropertyChanged();
                SearchConversations(historyName);
            }
        }
        public History? SelectedHistory
        {
            get => selectedHistory;
            set
            {
                selectedHistory = value;
                OnPropertyChanged();

                if (selectedHistory != null)
                {
                    LoadHistoryConversation(selectedHistory.path);
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /**********
         *** COMMANDS
         **********/

        public ICommand Host
        {
            get
            {
                if (host == null)
                    host = new HostCommand(this);
                return host;
            }
            set
            {
                host = value;
            }
        }

        public ICommand Connect
        {
            get
            {
                if (connect == null)
                    connect = new ConnectCommand(this);
                return connect;
            }
            set
            {
                connect = value;
            }
        }

        public ICommand Disconnect
        {
            get
            {
                if (disconnect == null)
                    disconnect = new DisconnectCommand(this);
                return disconnect;
            }
            set
            {
                disconnect = value;
            }
        }
        public ICommand Accept
        {
            get
            {
                if (accept == null)
                    accept = new AcceptCommand(this);
                return accept;
            }
            set
            {
                accept = value;
            }
        }

        public ICommand Decline
        {
            get
            {
                if (decline == null)
                    decline = new DeclineCommand(this);
                return decline;
            }
            set
            {
                decline = value;
            }
        }

        public ICommand Send
        {
            get
            {
                if (send == null)
                    send = new SendCommand(this);
                return send;
            }
            set
            {
                send = value;
            }
        }

        public ICommand Buzz
        {
            get
            {
                if (buzz == null)
                    buzz = new BuzzCommand(this);
                return buzz;
            }
            set
            {
                buzz = value;
            }
        }

        public ICommand History
        {
            get
            {
                if (history == null)
                    history = new HistoryCommand(this);
                return history;
            }
            set
            {
                history = value;
            }
        }

        /**********
        *** NETWORK UPDATES
        **********/

        private void NetworkPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {

                if (e.PropertyName == nameof(NetworkManager.ErrorData))
                {
                    InfoMessages.Insert(0, NetworkManager.ErrorData);
                    return;
                }

                Data? data = NetworkManager.LatestData;

                switch (data.connectionType)
                {
                    case "Handshake":
                        InfoMessages.Insert(0, $"{data.name} connected!");
                        ConnectedTo = data.name;
                        OpenConnectWindow(data.name);
                        break;

                    case "AcceptHandshake":
                        InfoMessages.Insert(0, $"{data.name} accepted the connection!");
                        ConnectedTo = data.name;
                        openChatWindow(data.name);
                        break;

                    case "Message":
                        StoreMessage(Name, data.name, data.message, false);
                        break;

                    case "Buzz":
                        InfoMessages.Insert(0, $"{data.name} sent a buzz!");
                        PlayBuzz();
                        break;

                    case "Disconnect":
                        InfoMessages.Insert(0, $"{data.name} disconnected!");
                        chatWindow?.Close();
                        connectWindow?.Close();
                        break;
                }
            });
        }

        private void OpenConnectWindow(string Name)
        {
            connectWindow = new ConnectWindow();
            connectWindow.DataContext = this;
            connectWindow.ShowDialog();
        }

        public void openChatWindow(string connectedTo)
        {
            BeginConversation(connectedTo);
            chatWindow = new ChatWindow();
            chatWindow.DataContext = this;
            chatWindow.ShowDialog();
        }

        /**********
        *** BUTTONS
        **********/

        public void StartHost()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a name first!");
                return;
            }
            InfoMessages.Insert(0, $"{Name} is now hosting {IP}:{Port}.");
            NetworkManager.Host(Name, Port, IP);
        }

        public void StartConnect()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a name first!");
                return;
            }
            InfoMessages.Insert(0, $"{Name} is now connecting to {IP}:{Port}."); 
            NetworkManager.Connect(Name, Port, IP);
        }
        public void StartDisconnect()
        {
            InfoMessages.Insert(0, $"{Name} is disconnecting");
            chatWindow?.Close();
            NetworkManager.Disconnect(Name, Port, IP);
        }

        public void StartAccept()
        {
            InfoMessages.Insert(0, $"{Name} has accepted the connection");
            NetworkManager.AcceptConnection(Name, Port, IP);
            connectWindow.Close();
            openChatWindow(connectedTo);
        }

        public void StartDecline()
        {
            InfoMessages.Insert(0, $"{Name} declined the connection");
            connectWindow.Close();
            NetworkManager.DeclineConnection(Name, Port, IP);
        }

        public void StartSend()
        {
            StoreMessage(Name, connectedTo, Message, true);
            NetworkManager.SendMessage(Name, Port, IP, Message);
            Message = "";
            OnPropertyChanged(nameof(Message));
        }

        public void StartBuzz()
        {
            NetworkManager.SendBuzz(Name, Port, IP, Message);
        }

        public void StartHistory()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a name first!");
                return;
            }
            historyWindow = new HistoryWindow();
            historyWindow.DataContext = this;
            historyWindow.ShowDialog();
        }

        /**********
        *** FUNCTIONS
        **********/

        public void BeginConversation(string otherPerson)
        {
            string chatFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"chats");
            Directory.CreateDirectory(chatFolder);
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd'%'HH-mm-ss");
            /* Exempel: alice%bob%2026-12-20%16-54-13 */
            string fileName = $"{Name.ToLowerInvariant()}%{otherPerson.ToLowerInvariant()}%{timestamp}.json";
            currentChatPath = Path.Combine(chatFolder, fileName);
            ChatMessages.Clear();
        }
        public void StoreMessage(string NameSelf, string NameOther, string Message, bool isSender)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Message message = new Message(NameSelf, NameOther, timestamp, Message, isSender);
            ChatMessages.Add(message);
            string jsonMessage = JsonSerializer.Serialize(ChatMessages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(currentChatPath, jsonMessage);
        }
        public void PlayBuzz()
        {
            string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"sounds","buzz.wav");
            SoundPlayer player = new SoundPlayer(soundPath);
            player.Play();   
        }

        public void SearchConversations(string historyName)
        {
            HistoryChats.Clear();
            if (string.IsNullOrWhiteSpace(historyName))
                return;
            string chatFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chats");
            string[] files = Directory.GetFiles(chatFolder, "*.json");
            var histories = files
                .Select(file => new
                {
                    File = file,
                    Parts = Path.GetFileNameWithoutExtension(file).Split('%')
                })
                .Where(x => x.Parts[0].Equals(Name, StringComparison.OrdinalIgnoreCase))
                .Where(x => x.Parts[1].StartsWith(historyName, StringComparison.OrdinalIgnoreCase))
                .Select(x => new History(x.Parts[1],DateTime.ParseExact(x.Parts[2] + x.Parts[3],"yyyy-MM-ddHH-mm-ss",System.Globalization.CultureInfo.InvariantCulture),x.File));
            foreach (var history in histories)
                HistoryChats.Add(history);
        }

        public void LoadHistoryConversation(string filePath)
        {
            HistoryChatMessages.Clear();
            string json = File.ReadAllText(filePath);
            List<Message> messages = JsonSerializer.Deserialize<List<Message>>(json)
                ?? new List<Message>();
            foreach (Message message in messages.OrderBy(m => m.date))
            {
                HistoryChatMessages.Add(message);
            }
        }
    }
}
