using Authi.App.Logic.Data;
using Authi.Common.Client;
using Authi.Common.Extensions;
using System;

namespace Authi.App.Logic.ViewModels
{
    public class CredentialViewModel : ViewModelBase
    {
        public string Title
        {
            get => Get<string>() ?? string.Empty;
            set => Set(value);
        }

        public string? Subtitle
        {
            get => Get<string>();
            set => Set(value);
        }

        public string Secret
        {
            get => Get<string>() ?? string.Empty;
            set => Set(value);
        }

        public string? Algorithm
        {
            get => Get<string>();
            set => Set(value);
        }

        public int? Digits
        {
            get => Get<int?>();
            set => Set(value);
        }

        public int? Period
        {
            get => Get<int?>();
            set => Set(value);
        }

        public string? Totp
        {
            get => Get<string>();
            internal set
            {
                Set(value);
                UpdateDisplayTotp();
            }
        }

        private async void UpdateDisplayTotp()
        {
            if (string.IsNullOrEmpty(Totp))
            {
                DisplayTotp = "!";
            }
            else if (await Services.Settings.IsHideCodesEnabled.GetAsync() ?? false)
            {
                DisplayTotp = string.Empty;
            }
            else
            {
                var mid = Totp.Length / 2;
                DisplayTotp = string.Concat(Totp.AsSpan(0, mid), " ", Totp.AsSpan(mid));
            }
        }

        public string DisplayTotp
        {
            get => Get<string>() ?? string.Empty;
            private set => Set(value);
        }

        public bool IsEditing
        {
            get => Get<bool>();
            set => Set(value);
        }

        internal Credential Model { get; private set; }

        public CredentialViewModel(Credential dto)
        {
            Model = dto;
            UpdateModel(dto);
        }

        public void CopyToClipboard()
        {
            if (IsEditing)
            {
                IsEditing = false;
                return;
            }

            if (string.IsNullOrEmpty(Totp))
            {
                return;
            }

            Services.Clipboard.SetTextAsync(Totp);
            Services.Messenger.Copied.Publish(this);
        }

        public void Edit()
        {
            IsEditing = false;
            Services.Messenger.NavigationPush.Publish(this, new EditCredentialViewModel(this));
        }

        public void Delete()
        {
            IsEditing = false;
            Services.Messenger.DeleteCredential.Publish(this, this);
        }

        internal void UpdateModel(Credential dto)
        {
            Model = dto;
            Model.MapPropertiesTo(this);
            Totp = CalculateTotp();
        }

        internal string? CalculateTotp()
        {
            if (string.IsNullOrEmpty(Secret))
            {
                return null;
            }
            TotpGenerator.TryCalculateTotp(Secret, Algorithm, Digits, Period, Services.Clock, out var totp);
            return totp;
        }
    }
}
