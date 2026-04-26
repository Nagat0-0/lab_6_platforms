using System.Collections.Generic;
using System.Text;

public class TeamsJournal
{
    private List<TeamsJournalEntry> _journal = new List<TeamsJournalEntry>();

    public void HandleResearchTeamAdded(object source, TeamListHandlerEventArgs args)
    {
        _journal.Add(new TeamsJournalEntry(args.CollectionName, args.ChangeType, args.ElementNumber));
    }

    public void HandleResearchTeamInserted(object source, TeamListHandlerEventArgs args)
    {
        _journal.Add(new TeamsJournalEntry(args.CollectionName, args.ChangeType, args.ElementNumber));
    }

    public override string ToString()
    {
        if (_journal.Count == 0) return "Журнал порожній.";

        StringBuilder sb = new StringBuilder();
        foreach (var entry in _journal)
        {
            sb.AppendLine(entry.ToString());
        }
        return sb.ToString();
    }
}