using Assignment__7_;
using System;
using System;

public class DeliveryCenter
{
    private const int MaxShipments = 20;

    private string _centerName;
    private Shipment[] _shipments = new Shipment[MaxShipments]; // private array, max 20
    private int _count;                                         // how many are stored

    public string CenterName
    {
        get => _centerName;
        set
        {
            // ASSUMPTION: same kind of rule as Assignment 01 (not visible in the screenshot).
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Center name cannot be empty.");
            _centerName = value.Trim();
        }
    }

    public int Count => _count;

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // ---------- Indexers (ASSUMPTION: replace with your Assignment 01 versions) ----------

    // By position: center[0]
    public Shipment_Class   this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Invalid shipment index.");
            return _shipments[index];
        }
    }

    // By tracking code: center["TRK-001"] (returns null if not found)
    public Shipment_Class this[string trackingCode]
    {
        get
        {
            int i = FindIndex(trackingCode);
            return i >= 0 ? _shipments[i] : null;
        }
    }

    // ---------- Methods ----------

    // ASSUMPTION: Assignment 01 version returns bool (false if null, full, or duplicate code).
    public bool AddShipment(Shipment_Class shipment)
    {
        if (shipment == null || _count >= MaxShipments)
            return false;
        if (FindIndex(shipment.TrackingCode) >= 0)
            return false;

        _shipments[_count] = shipment;
        _count++;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        int index = FindIndex(trackingCode);
        if (index < 0)
            return false;

        // Shift everything after the removed item one step to the left
        for (int i = index; i < _count - 1; i++)
            _shipments[i] = _shipments[i + 1];

        _shipments[_count - 1] = null;
        _count--;
        return true;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"===== {CenterName} ({_count}/{MaxShipments}) =====");

        if (_count == 0)
        {
            Console.WriteLine("No shipments stored.");
            return;
        }

        for (int i = 0; i < _count; i++)
            _shipments[i].PrintShipment();
    }

    // Helper: returns the index of the shipment with this tracking code, or -1
    private int FindIndex(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            return -1;

        for (int i = 0; i < _count; i++)
        {
            if (string.Equals(_shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }
}
