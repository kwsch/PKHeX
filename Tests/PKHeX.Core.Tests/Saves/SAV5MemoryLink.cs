using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Saves;

public class SAV5MemoryLink
{
    [Fact]
    public void B2W2_MysteryGiftBackupAndMemoryLink_UseDistinctOffsets()
    {
        var sav = new SAV5B2W2();

        sav.MysteryGiftBackup1Data.Length.Should().Be(SAV5.MysteryGiftBackupSize);
        sav.MysteryGiftBackup2Data.Length.Should().Be(SAV5.MysteryGiftBackupSize);
        sav.MemoryLinkData.Length.Should().Be(SAV5B2W2.MemoryLinkRegionSize);

        const byte backupMarker = 0xA5;
        const byte linkMarker = 0x5A;

        var backup = sav.MysteryGiftBackup1Data.Span;
        backup[0] = backupMarker;
        sav.Data[SAV5B2W2.MysteryGiftBackup1Offset].Should().Be(backupMarker);
        sav.Data[SAV5B2W2.MemoryLinkOffset].Should().NotBe(backupMarker);

        var link = sav.MemoryLinkData.Span;
        link[0] = linkMarker;
        sav.Data[SAV5B2W2.MemoryLinkOffset].Should().Be(linkMarker);
        sav.Data[SAV5B2W2.MysteryGiftBackup1Offset].Should().Be(backupMarker);
    }

    [Fact]
    public void BW_MysteryGiftBackupUsesOutsideSaveOffsets()
    {
        var sav = new SAV5BW();

        sav.MysteryGiftBackup1Data.Length.Should().Be(SAV5.MysteryGiftBackupSize);
        SAV5BW.MysteryGiftBackup1Offset.Should().Be(0x7F800);
        SAV5BW.MysteryGiftBackup2Offset.Should().Be(0x7FC00);
    }
}