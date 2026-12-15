using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Tests
{
    public class ResourceSupplyTests
    {
        private ResourceSupply supply = null!;

        [SetUp]
        public void Setup()
        {
            // Wird vor JEDEM einzelnen Test automatisch neu ausgeführt.
            // So startet jeder Test garantiert mit einer frischen, vollen Bank (je 19 Karten).
            supply = new ResourceSupply();
        }

        [Test]
        public void Constructor_InitializesAllResourcesWith19()
        {
            // Arrange passiert bereits in Setup()

            // Act & Assert: Alle 5 Rohstoffarten müssen zu Beginn genau 19 Karten haben
            foreach (ResourceType resource in Enum.GetValues<ResourceType>())
            {
                Assert.That(supply.GetCount(resource), Is.EqualTo(19));
            }
        }

        [Test]
        public void PickResources_WithValidAmount_ReturnsTrueAndDecreasesCount()
        {
            // Arrange (Vorbereiten)
            int amountToPick = 3;

            // Act (Ausführen)
            bool result = supply.PickResources(ResourceType.Wood, amountToPick);

            // Assert (Prüfen)
            Assert.That(result, Is.True);
            Assert.That(supply.GetCount(ResourceType.Wood), Is.EqualTo(16));
            Assert.That(supply.GetCount(ResourceType.Brick), Is.EqualTo(19));
        }

        [Test]
        public void PickResources_WithExactAvailableAmount_ReturnsTrueAndLeavesZero()
        {
            // Act: Grenzwert testen – genau alle 19 vorhandenen Karten nehmen
            bool result = supply.PickResources(ResourceType.Ore, 19);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(supply.GetCount(ResourceType.Ore), Is.EqualTo(0));
        }

        [Test]
        public void PickResources_WithMoreThanAvailable_ReturnsFalseAndDoesNotChangeCount()
        {
            // Act: Mehr als die 19 vorhandenen Karten anfordern
            bool result = supply.PickResources(ResourceType.Wool, 20);

            // Assert: Ablehnung UND Bestand darf sich nicht verändert haben
            Assert.That(result, Is.False);
            Assert.That(supply.GetCount(ResourceType.Wool), Is.EqualTo(19));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-5)]
        public void PickResources_WithZeroOrNegativeAmount_ReturnsFalseAndDoesNotChangeCount(int invalidAmount)
        {
            // Act
            bool result = supply.PickResources(ResourceType.Grain, invalidAmount);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(supply.GetCount(ResourceType.Grain), Is.EqualTo(19));
        }

        [Test]
        public void InsertResources_WhenBelowMax_ReturnsTrueAndIncreasesCount()
        {
            // Arrange: Zuerst 5 Karten entnehmen, damit wieder Platz in der Bank ist (Bestand = 14)
            supply.PickResources(ResourceType.Brick, 5);

            // Act: 3 Karten zurücklegen
            bool result = supply.InsertResources(ResourceType.Brick, 3);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(supply.GetCount(ResourceType.Brick), Is.EqualTo(17));
        }

        [Test]
        public void InsertResources_ExceedingMaxOf19_ReturnsFalseAndDoesNotChangeCount()
        {
            // Act: Bank ist schon voll (19) -> eine weitere Karte darf nicht angenommen werden
            bool result = supply.InsertResources(ResourceType.Wood, 1);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(supply.GetCount(ResourceType.Wood), Is.EqualTo(19));
        }

        [TestCase(0)]
        [TestCase(-2)]
        public void InsertResources_WithZeroOrNegativeAmount_ReturnsFalseAndDoesNotChangeCount(int invalidAmount)
        {
            // Arrange: Erst Platz schaffen, damit nicht die Obergrenze (19), sondern wirklich
            // die ungültige Menge der Grund für das false ist
            supply.PickResources(ResourceType.Wood, 5);

            // Act
            bool result = supply.InsertResources(ResourceType.Wood, invalidAmount);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(supply.GetCount(ResourceType.Wood), Is.EqualTo(14));
        }
    }
}
