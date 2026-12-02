using Chartboost.Mediation.Vungle;
using Chartboost.Mediation.Vungle.Common;
using Chartboost.Testing;
using NUnit.Framework;

namespace Chartboost.Tests
{
    internal class VungleAdapterTests
    {
        private const string Default = "VungleDefault";

        [Test]
        public void Identity() => AdapterContract.AssertIdentity("vungle", "Vungle", VungleAdapter.AdapterUnityVersion,
            VungleAdapter.PartnerIdentifier, VungleAdapter.PartnerDisplayName, VungleAdapter.AdapterNativeVersion, VungleAdapter.PartnerSDKVersion);

        [Test]
        public void BackButtonImmediatelyEnabledKeepsItsValue()
            => AdapterContract.AssertKeeps(() => VungleAdapter.BackButtonImmediatelyEnabled, value => VungleAdapter.BackButtonImmediatelyEnabled = value, true, false);

        [Test]
        public void AdOrientationKeepsItsValue()
            => AdapterContract.AssertKeeps<VungleAdOrientation?>(() => VungleAdapter.AdOrientation, value => VungleAdapter.AdOrientation = value,
                VungleAdOrientation.PORTRAIT, VungleAdOrientation.LANDSCAPE, VungleAdOrientation.AUTO_ROTATE, null);

        [TestCase(true), TestCase(false)]
        public void SetGDPRStatusOverrideLogsOnTheDefault(bool value)
            => AdapterContract.AssertDefaultSetterLogs(nameof(VungleAdapter.SetGDPRStatusOverride), Default, () => VungleAdapter.SetGDPRStatusOverride(value));

        [TestCase(true), TestCase(false)]
        public void SetCCPAStatusOverrideLogsOnTheDefault(bool value)
            => AdapterContract.AssertDefaultSetterLogs(nameof(VungleAdapter.SetCCPAStatusOverride), Default, () => VungleAdapter.SetCCPAStatusOverride(value));
    }
}
