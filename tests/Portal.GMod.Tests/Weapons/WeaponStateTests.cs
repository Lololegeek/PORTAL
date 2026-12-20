namespace Portal.GMod.Tests.Weapons;

public sealed class WeaponStateTests
{
    [Fact]
    public void Hold_type_is_kept_and_sent_to_the_scripted_weapon()
    {
        var output = GModFixture.Output(
            """
            local SWEP = {}
            function SWEP:SetWeaponHoldType(holdType) print("hold", holdType) end
            weapons.Register(SWEP, "wep")
            local weapon = ents.Create("wep")
            weapon:SetHoldType("pistol")
            print(weapon:GetHoldType())
            """);

        Assert.Equal(["hold\tpistol", "pistol"], output);
    }

    [Fact]
    public void Fire_times_are_kept_per_weapon()
    {
        var output = GModFixture.Output(
            """
            weapons.Register({}, "wep")
            local a = ents.Create("prop_physics")
            local weapon = ents.Create("wep")
            weapon:SetNextPrimaryFire(2.5)
            print(weapon:GetNextPrimaryFire(), weapon:GetNextSecondaryFire(), a:GetClass())
            """);

        Assert.Equal(["2.5\t0\tprop_physics"], output);
    }

    [Fact]
    public void Switching_to_the_default_weapon_keeps_the_active_one_without_a_choice()
    {
        var output = GModFixture.Output(
            """
            weapons.Register({}, "first")
            weapons.Register({}, "second")
            local bob = player.CreateNextBot("Bob")
            bob:Give("first")
            bob:Give("second")
            bob:SwitchToDefaultWeapon()
            print(bob:GetActiveWeapon():GetClass())
            """);

        Assert.Equal(["first"], output);
    }
}
