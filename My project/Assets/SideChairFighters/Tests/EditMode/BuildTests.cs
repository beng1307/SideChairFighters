using System;
using System.IO;
using NUnit.Framework;
using UnityEditor.Build;

namespace SCF.Tests
{
    public sealed class BuildTests
    {
        [Test]
        public void NoPrivateIdOrTestFileInDepot()
        {
            string temp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
            try
            {
                Assert.Throws<BuildFailedException>(()=>DepotGuard.Check(false,480,temp));
                Assert.Throws<BuildFailedException>(()=>DepotGuard.Check(false,0,temp));
                Assert.DoesNotThrow(()=>DepotGuard.Check(true,480,temp));
                File.WriteAllText(Path.Combine(temp,"steam_appid.txt"),"480");
                Assert.Throws<BuildFailedException>(()=>DepotGuard.Check(false,uint.MaxValue,temp));
            }
            finally { Directory.Delete(temp,true); }
        }
    }
}
