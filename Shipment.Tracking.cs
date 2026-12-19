#region Shipment Tracking

public abstract partial class Shipment
{
    private string trackingStatus = "Ready";

    public string GetTrackingStatus()
    {
        return trackingStatus;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (!string.IsNullOrWhiteSpace(newStatus))
        {
            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }

    partial void OnTrackingStatusChanged(string newStatus);
}

#endregion