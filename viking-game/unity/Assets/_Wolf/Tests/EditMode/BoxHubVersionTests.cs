using System;
using NUnit.Framework;
using Wolf.Release;

namespace Wolf.Tests
{
    /// <summary>version.txt in Box Hub's form (tech 1.3.1): the Wolf's library id, then the build.</summary>
    public sealed class BoxHubVersionTests
    {
        [Test]
        public void TheLineIsTheLibraryIdAndTheBuild()
        {
            Assert.AreEqual("3.0.212", BoxHubVersion.Line(212));
            Assert.AreEqual(3, BoxHubVersion.Line(0).Split('.').Length);
            Assert.Throws<ArgumentOutOfRangeException>(() => BoxHubVersion.Line(1000000));
            Assert.Throws<ArgumentOutOfRangeException>(() => BoxHubVersion.Line(-1));
        }
    }
}
