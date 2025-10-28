using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using JLCounter.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace JLCounter.ViewModels
{
    internal class CounterViewModels : ObservableObject, IQueryAttributable
    {
        private Models.Counter _counter;
        public int c;
        public string Count
        {
            get => _counter.Count; 
            set
            {
                if (_counter.Count != value)
                {
                    _counter.Count = value;
                    OnPropertyChanged();
                }
            }
        }
        public string CounterName
        {
            get => _counter.Name;
            set
            {
                if (_counter.Name != value)
                {
                    _counter.Name = value;
                    OnPropertyChanged(nameof(CounterName));
                }
            }
        }
        public string InitialCounterValue
        {
            get => _counter.InitialValue;
            set
            {
                if (_counter.InitialValue != value)
                {
                    _counter.InitialValue = value;
                    OnPropertyChanged(nameof(InitialCounterValue));
                }
            }
        }
        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        private bool _isNotEditing;
        public bool IsNotEditing
        {
            get => _isNotEditing;
            set => SetProperty(ref _isNotEditing, value);
        }
        public DateTime Date => _counter.Date;
        public string Identifier => _counter.FileName;
        public bool isEditing = false;
        public ICommand IncrCommand { get; private set; }
        public ICommand DecrCommand { get; private set; }
        public ICommand SetDefaultCounter { get; private set; }
        public ICommand SaveRelayCommand { get; private set; }
        public ICommand DeleteRelayCommand { get; private set; }

        public CounterViewModels()
        {
            _counter = new Models.Counter();
            IncrCommand = new AsyncRelayCommand(Incr);
            DecrCommand = new AsyncRelayCommand(Decr);
            SetDefaultCounter = new AsyncRelayCommand(SetDefault);
            SaveRelayCommand = new AsyncRelayCommand(Save);
            DeleteRelayCommand = new AsyncRelayCommand(Delete);
        }

        public CounterViewModels(Models.Counter counter)
        {
            _counter = counter;
            IncrCommand = new AsyncRelayCommand(Incr);
            DecrCommand = new AsyncRelayCommand(Decr);
            SetDefaultCounter = new AsyncRelayCommand(SetDefault);
            SaveRelayCommand = new AsyncRelayCommand(Save);
            DeleteRelayCommand = new AsyncRelayCommand(Delete);
        }
        async Task SetDefault()
        {
            if (!Int32.TryParse(_counter.InitialValue, out _))
            {
                InitialCounterValue = "Counter can only be set to int values";
            }
            else
            {
                Count = _counter.InitialValue;
                Save();
                IsEditing = false;
                IsNotEditing = true;
                RefreshProperties();
            }
        }
        async Task Incr()
        { 
            c = Int32.Parse(_counter.Count);
            c++;
            Count = c.ToString();
            Save();
        }
        async Task Decr()
        {
            c = Int32.Parse(_counter.Count);
            c--;
            Count = c.ToString();
            Save();
        }
        async Task Save()
        {
            string oldFileName = _counter.FileName;

            _counter.Date = DateTime.Now;
            _counter.Save();
            Trace.WriteLine(FileSystem.AppDataDirectory);

            WeakReferenceMessenger.Default.Send(new FileSavedMessage(oldFileName, _counter.FileName));
        }
        public class FileSavedMessage : ValueChangedMessage<(string OldFileName, string NewFileName)>
        {
            public string OldFileName => Value.OldFileName;
            public string NewFileName => Value.NewFileName;
            public FileSavedMessage(string oldFileName, string newFileName) : base((oldFileName, newFileName)) { }
        }

        async Task Delete()
        {
            _counter.Delete();
            WeakReferenceMessenger.Default.Send(new FileDeletedMessage(_counter.FileName));
            await Shell.Current.GoToAsync("..");
        }
        public class FileDeletedMessage : ValueChangedMessage<string>
        {
            public FileDeletedMessage(string value) : base(value) { }
        }
        

        void IQueryAttributable.ApplyQueryAttributes(System.Collections.Generic.IDictionary<string, object> query)
        {
            if (query.ContainsKey("load"))
            {
                _counter = Models.Counter.Load(query["load"].ToString());
                RefreshProperties();
            }
            if (query.ContainsKey("isEditing"))
            {
                IsEditing = Convert.ToBoolean(query["isEditing"]);
                Trace.WriteLine($"isEditing: {IsEditing}");
                IsNotEditing = !IsEditing;
                RefreshProperties();
            }
        }

        public void Reload()
        {
            _counter = Models.Counter.Load(_counter.FileName);
            RefreshProperties();
        }

        public void RefreshProperties()
        {
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(Date));
            OnPropertyChanged(nameof(CounterName));
            OnPropertyChanged(nameof(IsEditing));
            OnPropertyChanged(nameof(IsNotEditing));
        }
    }
}
