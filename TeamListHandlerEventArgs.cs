using System;

public delegate void TeamListHandler(object source, TeamListHandlerEventArgs args);

public class TeamListHandlerEventArgs : EventArgs
{
    public string CollectionName { get; set; }
    public string ChangeType { get; set; }
    public int ElementNumber { get; set; }

    public TeamListHandlerEventArgs(string collectionName, string changeType, int elementNumber)
    {
        CollectionName = collectionName;
        ChangeType = changeType;
        ElementNumber = elementNumber;
    }

    public override string ToString()
    {
        return $"[Подія] Колекція: '{CollectionName}', Тип зміни: {ChangeType}, Індекс елемента: {ElementNumber}";
    }
}