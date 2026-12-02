using Authi.App.Logic.Data;
using Authi.Common.Client;
using Authi.Common.Extensions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Authi.App.Logic.ViewModels
{
    public interface ICredentialEditorViewModel : INotifyPropertyChanged
    {
        string PageTitle { get; }
        string Title { get; set; }
        string Subtitle { get; set; }
        string Secret { get; set; }

        string Algorithm { get; set; }
        int Digits { get; set; }
        int Period { get; set; }
        int MinDigits { get; }
        int MaxDigits { get; }
        bool CanSave { get; }
        IReadOnlyCollection<string> SupportedAlgorithms { get; }
        IReadOnlyCollection<int> SupportedDigits { get; }
        bool QrScanned(string code);
        void Save();
        void Close();
    }

    public abstract class CredentialEditorViewModelBase : ViewModelBase, ICredentialEditorViewModel
    {
        public abstract string PageTitle { get; }

        public string Title
        {
            get => Get<string>() ?? string.Empty;
            set
            {
                Set(value);
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public string Subtitle
        {
            get => Get<string>() ?? string.Empty;
            set
            {
                Set(value);
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public string Secret
        {
            get => Get<string>() ?? string.Empty;
            set
            {
                Set(value);
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public string Algorithm
        {
            get => Get<string>() ?? TotpGenerator.DefaultAlgorithm;
            set => Set(value);
        }

        public int Digits
        {
            get => Get<int?>() ?? TotpGenerator.DefaultDigits;
            set => Set(value);
        }

        public int Period
        {
            get => Get<int?>() ?? TotpGenerator.DefaultPeriod;
            set => Set(value);
        }
        public int MinDigits => TotpGenerator.MinDigits;
        public int MaxDigits => TotpGenerator.MaxDigits;

        public bool CanSave => !string.IsNullOrEmpty(Title) && !string.IsNullOrEmpty(Secret);

        public IReadOnlyCollection<string> SupportedAlgorithms { get; } =
        [
            Algorithms.Sha1,
            Algorithms.Sha256,
            Algorithms.Sha512
        ];

        public IReadOnlyCollection<int> SupportedDigits { get; } = [ 6, 7, 8 ];

        internal Credential Model { get; private set; }

        protected CredentialEditorViewModelBase(Credential dto)
        {
            Model = dto;
            UpdateModel(dto);
        }

        public abstract void Save();

        public bool QrScanned(string code)
        {
            if (OtpauthUri.TryParse(code, out var otpauth))
            {
                Title = otpauth.Issuer;
                Secret = otpauth.Secret;
                Subtitle = otpauth.Account ?? string.Empty;
                Algorithm = otpauth.Algorithm ?? TotpGenerator.DefaultAlgorithm;
                Digits = otpauth.Digits ?? TotpGenerator.DefaultDigits;
                Period = otpauth.Period ?? TotpGenerator.DefaultPeriod;
                return true;
            }
            return false;
        }

        public void Close()
        {
            Services.Messenger.NavigationPop.Publish(this);
        }

        private void UpdateModel(Credential dto)
        {
            Model = dto;
            Model.MapPropertiesTo(this);
        }

        protected void ApplyChanges()
        {
            this.MapPropertiesTo(Model);
            Model.Algorithm = Algorithm == TotpGenerator.DefaultAlgorithm ? null : Algorithm;
            Model.Digits = Digits == TotpGenerator.DefaultDigits ? null : Digits;
            Model.Period = Period == TotpGenerator.DefaultPeriod ? null : Period;
        }
    }
}
