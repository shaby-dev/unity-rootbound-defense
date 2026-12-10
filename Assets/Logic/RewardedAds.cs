using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using GoogleMobileAds.Common;

namespace RootboundDefense
{
    internal sealed class RewardedAds : IDisposable
    {
        private const string TestRewardedId = "ca-app-pub-3940256099942544/5224354917";
        private RewardedAd ready;
        private RewardedAd showing;
        private bool initialized;
        private bool disposed;
        private bool loading;
        private bool consentPending;

        internal bool Available => ready != null && ready.CanShowAd() && ConsentInformation.CanRequestAds();
        internal bool PrivacyRequired => ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        internal bool Busy => showing != null;

        internal void Initialize()
        {
            if (disposed || consentPending) return;
            consentPending = true;
            ConsentInformation.Update(new ConsentRequestParameters(), error => OnMain(() =>
            {
                if (error != null)
                {
                    consentPending = false;
                    InitializeIfAllowed();
                    return;
                }
                ConsentForm.LoadAndShowConsentFormIfRequired(_ => OnMain(() =>
                {
                    consentPending = false;
                    InitializeIfAllowed();
                }));
            }));
        }

        internal void OpenPrivacy()
        {
            if (!PrivacyRequired || Busy) return;
            ConsentForm.ShowPrivacyOptionsForm(error => OnMain(() =>
            {
                ready?.Destroy();
                ready = null;
                if (error == null) InitializeIfAllowed();
            }));
        }

        internal void Retry()
        {
            if (ConsentInformation.CanRequestAds()) InitializeIfAllowed();
            else Initialize();
        }

        internal void Show(Action grantReward)
        {
            if (!Available || Busy) return;
            showing = ready;
            ready = null;
            bool rewarded = false;
            showing.Show(_ => OnMain(() =>
            {
                if (rewarded) return;
                rewarded = true;
                grantReward();
            }));
        }

        private void InitializeIfAllowed()
        {
            if (!ConsentInformation.CanRequestAds()) return;
            if (initialized) Load();
            else
            {
                initialized = true;
                MobileAds.Initialize(_ => OnMain(Load));
            }
        }

        private void Load()
        {
            if (disposed || loading || showing != null || !ConsentInformation.CanRequestAds() || ready != null) return;
            loading = true;
            RewardedAd.Load(TestRewardedId, new AdRequest(), (ad, error) =>
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    loading = false;
                    if (disposed || error != null || !ConsentInformation.CanRequestAds())
                    {
                        ad?.Destroy();
                        return;
                    }
                    ready = ad;
                    ad.OnAdFullScreenContentClosed += () => OnMain(Close);
                    ad.OnAdFullScreenContentFailed += _ => OnMain(Close);
                }));
        }

        private void Close()
        {
            showing?.Destroy();
            showing = null;
            Load();
        }

        private void OnMain(Action action)
            => MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (!disposed) action();
            });

        public void Dispose()
        {
            disposed = true;
            ready?.Destroy();
            showing?.Destroy();
            ready = showing = null;
        }
    }
}
