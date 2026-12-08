using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        Dolgozat d;

        [SetUp]
        public void Setup()
        {
            d = new Dolgozat();
        }
    }
}
