using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using JLCounter.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static JLCounter.ViewModels.CounterViewModels;

namespace JLCounter.ViewModels
{
    internal class CountersViewModel
    {
        public ObservableCollection<CounterViewModels> AllCounters { get; }
        public ICommand NewCounter { get; }
        public ICommand SelectCounterCommand { get; }

        public CountersViewModel()
        {
            AllCounters = new ObservableCollection<CounterViewModels>(Models.Counter.LoadAll().Select(n => new CounterViewModels(n)));
            NewCounter = new AsyncRelayCommand<CounterViewModels>(NewCounterAsync);
            SelectCounterCommand = new AsyncRelayCommand<CounterViewModels>(SelectCounterAsync);

            WeakReferenceMessenger.Default.Register<FileDeletedMessage>(this, (recipient, message) =>
            {
                string counterId = message.Value;
                CounterViewModels matchedCounter = AllCounters.Where(n => n.Identifier == counterId).FirstOrDefault();
                if (matchedCounter != null)
                {
                    AllCounters.Remove(matchedCounter);
                }
            });
            WeakReferenceMessenger.Default.Register<FileSavedMessage>(this, (recipient, message) =>
            {
                string counterId = message.Value;
                CounterViewModels matchedCounter = AllCounters.Where(n => n.Identifier == counterId).FirstOrDefault();

                if (matchedCounter != null)
                {
                    matchedCounter.Reload();
                    AllCounters.Move(AllCounters.IndexOf(matchedCounter), 0);
                }
                else
                {
                    AllCounters.Insert(0, new CounterViewModels(Counter.Load(counterId)));
                }
            });
        }

        private async Task NewCounterAsync(CounterViewModels counter)
        {
            await Shell.Current.GoToAsync($"{nameof(Views.CounterPage)}?isEditing=true");
        }

        private async Task SelectCounterAsync(CounterViewModels counter)
        {
            if (counter != null)
            {
                await Shell.Current.GoToAsync($"{nameof(Views.CounterPage)}?load={counter.Identifier}&isEditing=false");
            }
        }
    }
}
