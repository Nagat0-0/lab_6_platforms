public class TeamsJournalEntry
{
    public string CollectionName { get; set; }
    public string ChangeType { get; set; }
    public int ElementNumber { get; set; }

    public TeamsJournalEntry(string collectionName, string changeType, int elementNumber)
    {
        CollectionName = collectionName;
        ChangeType = changeType;
        ElementNumber = elementNumber;
    }

    public override string ToString()
    {
        return $"Колекція: '{CollectionName}', Зміна: '{ChangeType}', Номер: {ElementNumber}";
    }
}