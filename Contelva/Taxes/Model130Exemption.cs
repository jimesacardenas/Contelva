namespace Contelva.Taxes;

/// <summary>Why the model 130 of a quarter does not have to be filed.</summary>
public enum Model130Exemption
{
    ByWithholdings = 0,
    ByRefund = 1,
    /// <summary>The quarter ends before the activity starts.</summary>
    ActivityNotStarted = 2,
}
