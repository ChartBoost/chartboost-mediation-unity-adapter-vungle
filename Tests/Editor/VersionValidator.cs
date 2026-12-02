using Chartboost.Editor;
using Chartboost.Mediation.Vungle;
using NUnit.Framework;

namespace Chartboost.Mediation.Vungle.Tests.Editor
{
    internal class VersionValidator
    {
        private const string UnityPackageManagerPackageName = "com.chartboost.mediation.unity.adapter.vungle";
        private const string NuGetPackageName = "Chartboost.CSharp.Mediation.Unity.Adapter.Vungle";
        
        [Test]
        public void ValidateVersion() 
            => VersionCheck.ValidateVersions(UnityPackageManagerPackageName, NuGetPackageName, VungleAdapter.AdapterUnityVersion);
    }
}
