using MathService.AdminUI.ViewModels;
using MathService.Contracts;
using MathService.WindowsService.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MathService.WindowsService.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IMathService _mathService;

        public int A { get; set; }
        public int B { get; set; }

        public string Result { get; set; }
        public string Status { get; set; }

        public ICommand AddCommand { get; }

        public MainViewModel()
        {
            _mathService = MathServiceClient.Create();
            Status = _mathService.GetServiceInfo();
            AddCommand = new RelayCommand(Add);
        }

        private void Add()
        {
            Result = _mathService.Add(A, B).ToString();
            OnPropertyChanged(nameof(Result));
        }

    }
}
