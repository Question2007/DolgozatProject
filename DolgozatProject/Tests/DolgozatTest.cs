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


        [Test]
        public void PontfelveszAlap()
        {
            
            Assert.That(() => d.PontFelvesz(5), Throws.Nothing);
        }


        [Test]
        public void PontfelveszMinErtek()
        {

            Assert.That(() => d.PontFelvesz(-2), Throws.TypeOf<ArgumentException>());
        }


        [Test]
        public void PontfelveszMaxErtek()
        {

            Assert.That(() => d.PontFelvesz(112), Throws.TypeOf<ArgumentException>());
        }


        [Test]
        public void PontfelveszSikeres()
        {
            d.PontFelvesz(56);
            Assert.That(d.Pontok, Contains.Item(56)); //Is.EqualTo(1)
        }


        [Test]
        public void MindenkiMegirtaAlap()
        {
            d.PontFelvesz(60);
            d.PontFelvesz(85);
            Assert.That( d.MindenkiMegirta(), Is.True);
        }

        [Test]
        public void MindenkiMegirtaUres()
        {
            Assert.That(() => d.MindenkiMegirta(), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void MindenkiMegirtaHamis()
        {
            d.PontFelvesz(60);
            d.PontFelvesz(-1);
            Assert.That(d.MindenkiMegirta(), Is.False);
        }

        [Test]
        public void BukasSiker()
        {
            d.PontFelvesz(60);
            d.PontFelvesz(32);
            d.PontFelvesz(10);

            Assert.That(d.Bukas(), Is.EqualTo(2));
        }

        [Test]
        public void BukasNulla()
        {
            d.PontFelvesz(60);
            d.PontFelvesz(80);
            d.PontFelvesz(90);

            Assert.That(d.Bukas(), Is.EqualTo(0));
        }


        [Test]
        public void BukasUres()
        {
            Assert.That(() => d.Bukas(), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void ElegsegesAlap()
        {
            d.PontFelvesz(55);
            d.PontFelvesz(60);
            d.PontFelvesz(50);
            Assert.That(d.Elegseges(), Is.EqualTo(3));
        }

        [Test]
        public void ElegsegesNincs()
        {
            d.PontFelvesz(80);
            d.PontFelvesz(90);
            d.PontFelvesz(96);
            Assert.That(d.Elegseges(), Is.EqualTo(0));
        }

        [Test]
        public void ElegsegesHatarertek()
        {
            d.PontFelvesz(50);
            d.PontFelvesz(60);
            d.PontFelvesz(100);
            Assert.That(d.Elegseges(), Is.EqualTo(2));
        }

        [Test]
        public void KozepesAlap()
        {
            d.PontFelvesz(70);
            d.PontFelvesz(61);
            d.PontFelvesz(67);
            Assert.That(d.Kozepes(), Is.EqualTo(3));
        }

        [Test]
        public void KozepesNincs()
        {
            d.PontFelvesz(80);
            d.PontFelvesz(90);
            d.PontFelvesz(96);
            Assert.That(d.Kozepes(), Is.EqualTo(0));
        }

        [Test]
        public void KozepesHatarErtek()
        {
            d.PontFelvesz(70);
            d.PontFelvesz(61);
            d.PontFelvesz(100);
            Assert.That(d.Kozepes(), Is.EqualTo(2));
        }

        [Test]
        public void JoAlap()
        {
            d.PontFelvesz(71);
            d.PontFelvesz(80);
            d.PontFelvesz(75);
            Assert.That(d.Jo(), Is.EqualTo(3));
        }

        [Test]
        public void JoHatarErtek()
        {
            d.PontFelvesz(71);
            d.PontFelvesz(80);
            d.PontFelvesz(100);
            Assert.That(d.Jo(), Is.EqualTo(2));
        }

        [Test]
        public void JoNincs()
        {
            d.PontFelvesz(81);
            d.PontFelvesz(70);
            d.PontFelvesz(67);
            Assert.That(d.Jo(), Is.EqualTo(0));
        }

        [Test]
        public void JelesAlap()
        {
            d.PontFelvesz(81);
            d.PontFelvesz(90);
            d.PontFelvesz(100);
            Assert.That(d.Jeles(), Is.EqualTo(3));
        }

        [Test]
        public void JelesNincs()
        {
            d.PontFelvesz(80);
            d.PontFelvesz(70);
            d.PontFelvesz(67);
            Assert.That(d.Jeles(), Is.EqualTo(0));
        }

        [Test]
        public void Jeleshatarertek()
        {
            d.PontFelvesz(81);
            d.PontFelvesz(80);
            d.PontFelvesz(10);
            Assert.That(d.Jeles(), Is.EqualTo(1));
        }

        [Test]
        public void GyanusNegativ()
        {
            Assert.That(() => d.Gyanus(-12), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void GyanusTrue()
        {
            d.PontFelvesz(95);
            d.PontFelvesz(91);
            d.PontFelvesz(81);
            Assert.That(d.Gyanus(2), Is.True);
        }

        [Test]
        public void GyanusFalse()
        {
            d.PontFelvesz(95);
            d.PontFelvesz(91);
            d.PontFelvesz(81);
            Assert.That(d.Gyanus(3), Is.False);
        }


        [Test]
        public void ErvenytelenTrue()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(60);
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(52);

            Assert.That(d.Ervenytelen(), Is.True);
        }


        [Test]
        public void ErvenytelenPontFele()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(60);
            d.PontFelvesz(-1);
            d.PontFelvesz(52);

            Assert.That(d.Ervenytelen(), Is.True);
        }

        [Test]
        public void ErvenytelenFalse()
        {
            d.PontFelvesz(-1);
            d.PontFelvesz(60);
            d.PontFelvesz(66);
            d.PontFelvesz(52);

            Assert.That(d.Ervenytelen(), Is.False);
        }
    }
}
