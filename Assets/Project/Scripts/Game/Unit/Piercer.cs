public class Piercer : UnitBase
{
    protected override int GetHits()
    {
        return base.GetHits() + (int)UpgradeData.GetValue(UpgradeType.PierceHits);
    }

    protected override float GetDamage()
    {
        return base.GetDamage() + UpgradeData.GetValue(UpgradeType.PierceDamage);
    }

    protected override string GetInfo()
    {
        string hits = CSVMgr.instance.GetString("UNIT_TXT_HITS", GetHits());

        if (cell < 3)
        {
            return string.Format("{0}\n{1}", base.GetInfo(), hits);
        }

        return hits;
    }
}
