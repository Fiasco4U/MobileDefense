public class Shield : UnitBase
{
    public override int GetBlockMax()
    {
        if (cell >= 3)
        {
            return 0;
        }

        return base.GetBlockMax() + (int)UpgradeData.GetValue(UpgradeType.ShieldBlock);
    }
}
