using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

[JsonObject]
public class ResearchTeam : Team, IEnumerable, IComparer<ResearchTeam>
{
    private string _researchTopic  = null!;
    private TimeFrame _duration;
    private List<Person> _participants = new List<Person>();
    private List<Paper> _publications = new List<Paper>();

    public ResearchTeam(string researchTopic, string organization, int registrationNumber, TimeFrame duration)
        : base(organization, registrationNumber)
    {
        ResearchTopic = researchTopic;
        Duration = duration;
        Participants = new List<Person>();
        Publications = new List<Paper>();
    }

    public ResearchTeam() : this("Невідома тема", "Невідома організація", 1, TimeFrame.Year)
    {
    }

    public string ResearchTopic
    {
        get { return _researchTopic; }
        set { _researchTopic = value; }
    }

    public TimeFrame Duration
    {
        get { return _duration; }
        set { _duration = value; }
    }

    public List<Paper> Publications
    {
        get { return _publications; }
        set { _publications = value; }
    }

    public List<Person> Participants
    {
        get { return _participants; }
        set { _participants = value; }
    }

    public Paper? LatestPaper
    {
        get
        {
            if (_publications == null || _publications.Count == 0)
            {
                return null;
            }

            Paper latest = _publications[0];
            
            for (int i = 1; i < _publications.Count; i++)
            {
                Paper current = _publications[i];
                if (current.PublicationDate > latest.PublicationDate)
                {
                    latest = current;
                }
            }
            return latest;
        }
    }

    public bool this[TimeFrame index] => Duration == index;

    public void AddPapers(params Paper[] newPapers)
    {
        if (newPapers != null)
        {
            _publications.AddRange(newPapers);
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Дослідження: '{ResearchTopic}' ({Organization}), Реєстр. №: {RegistrationNumber}, Тривалість: {Duration}");
        sb.AppendLine("Список публікацій:");

        if (_publications.Count == 0)
        {
            sb.AppendLine("  Публікацій ще немає.");
        }
        else
        {
            foreach (Paper p in _publications) 
            {
                sb.AppendLine($"  - {p.ToString()}");
            }
        }

        sb.AppendLine("Список учасників:");
        if (_participants.Count == 0)
        {
            sb.AppendLine("  Учасників ще немає.");
        }
        else
        {
            foreach (Person p in _participants) 
            {
                sb.AppendLine($"  - {p.ToString()}");
            }
        }

        return sb.ToString();
    }

    public virtual string ToShortString() =>
    $"Дослідження: '{ResearchTopic}' ({Organization}), Реєстр. №: {RegistrationNumber}, Тривалість: {Duration}";

    [JsonIgnore]
    public Team TeamBase
    {
        get { return this; }
        set
        {
            Organization = value.Organization;
            RegistrationNumber = value.RegistrationNumber;
        }
    }

    public void AddParticipants(params Person[] newParticipants)
    {
        if (newParticipants != null)
        {
            _participants.AddRange(newParticipants);
        }
    }

    public override bool Equals(object? obj)
    {
        if (!base.Equals(obj)) 
        {
            return false;
        }

        ResearchTeam rt = (ResearchTeam)obj;

        if (ResearchTopic != rt.ResearchTopic || Duration != rt.Duration)
        {
            return false;
        }

        if (Participants.Count != rt.Participants.Count || Publications.Count != rt.Publications.Count)
        {
            return false;
        }

        for (int i = 0; i < Participants.Count; i++)
        {
            if (!Participants[i].Equals(rt.Participants[i]))
            {
                return false;
            }
        }

        for (int i = 0; i < Publications.Count; i++)
        {
            if (!Publications[i].Equals(rt.Publications[i]))
            {
                return false;
            }
        }

        return true;
    }

    public static bool operator ==(ResearchTeam? rt1, ResearchTeam? rt2)
    {
        if (ReferenceEquals(rt1, rt2)) return true;
        if (rt1 is null || rt2 is null) return false;
        return rt1.Equals(rt2);
    }

    public static bool operator !=(ResearchTeam? rt1, ResearchTeam? rt2)
    {
        return !(rt1 == rt2);
    }

    public override int GetHashCode()
    {
        int hash = base.GetHashCode();
        hash = HashCode.Combine(hash, ResearchTopic, Duration, Participants.Count, Publications.Count);
        return hash;
    }

    public IEnumerable GetPersonsWithoutPublications()
    {
        foreach (Person p in _participants)
        {
            bool hasPublication = false;
            foreach (Paper paper in _publications)
            {
                if (paper.Author.Equals(p))
                {
                    hasPublication = true;
                    break;
                }
            }
            if (!hasPublication)
            {
                yield return p;
            }
        }
    }

    public IEnumerable GetRecentPublications(int years)
    {
        DateTime limit = DateTime.Now.AddYears(-years);
        foreach (Paper p in _publications)
        {
            if (p.PublicationDate >= limit)
            {
                yield return p;
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        return new ResearchTeamEnumerator(_participants, _publications);
    }

    public IEnumerable GetPersonsWithMultiplePublications()
    {
        foreach (Person p in _participants)
        {
            int count = 0;
            foreach (Paper paper in _publications)
            {
                if (paper.Author.Equals(p))
                {
                    count++;
                }
            }
            if (count > 1)
            {
                yield return p;
            }
        }
    }

    public IEnumerable GetPublicationsFromLastYear()
    {
        DateTime limit = DateTime.Now.AddYears(-1);
        foreach (Paper p in _publications)
        {
            if (p.PublicationDate >= limit)
            {
                yield return p;
            }
        }
    }

    public int Compare(ResearchTeam? x, ResearchTeam? y)
    {
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        
        return string.Compare(x.ResearchTopic, y.ResearchTopic, StringComparison.OrdinalIgnoreCase);
    }

    public override object DeepCopy()
    {
        MemoryStream ms = new MemoryStream();
        try
        {
            string json = JsonConvert.SerializeObject(this);
            byte[] data = Encoding.UTF8.GetBytes(json);
            ms.Write(data, 0, data.Length);

            ms.Position = 0;

            StreamReader reader = new StreamReader(ms);
            string loadedJson = reader.ReadToEnd();
            return JsonConvert.DeserializeObject<ResearchTeam>(loadedJson) ?? new ResearchTeam();
        }
        catch
        {
            return new ResearchTeam();
        }
        finally
        {
            ms.Close();
        }
    }

    public bool Save(string filename)
    {
        StreamWriter? sw = null;
        try
        {
            sw = new StreamWriter(filename);
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            sw.Write(json);
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            sw?.Close();
        }
    }

    public bool Load(string filename)
    {
        StreamReader? sr = null;
        try
        {
            sr = new StreamReader(filename);
            string json = sr.ReadToEnd();
            
            ResearchTeam? temp = JsonConvert.DeserializeObject<ResearchTeam>(json);
            if (temp != null)
            {
                this.ResearchTopic = temp.ResearchTopic;
                this.Organization = temp.Organization;
                this.RegistrationNumber = temp.RegistrationNumber;
                this.Duration = temp.Duration;
                this.Participants = temp.Participants;
                this.Publications = temp.Publications;
            }
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            sr?.Close();
        }
    }

    public static bool Save(string filename, ResearchTeam obj)
    {
        StreamWriter? sw = null;
        try
        {
            sw = new StreamWriter(filename);
            string json = JsonConvert.SerializeObject(obj, Formatting.Indented);
            sw.Write(json);
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            sw?.Close();
        }
    }

    public static bool Load(string filename, ResearchTeam obj)
    {
        StreamReader? sr = null;
        try
        {
            sr = new StreamReader(filename);
            string json = sr.ReadToEnd();
            
            ResearchTeam? temp = JsonConvert.DeserializeObject<ResearchTeam>(json);
            if (temp != null)
            {
                obj.ResearchTopic = temp.ResearchTopic;
                obj.Organization = temp.Organization;
                obj.RegistrationNumber = temp.RegistrationNumber;
                obj.Duration = temp.Duration;
                obj.Participants = temp.Participants;
                obj.Publications = temp.Publications;
            }
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            sr?.Close();
        }
    }

    public bool AddFromConsole()
    {
        Console.WriteLine("Введіть дані публікації (формат: Назва, Ім'я, Прізвище, Рік народження, Рік публікації).");
        Console.WriteLine("Для скасування введіть 'exit' або натисніть Enter:");
        
        while (true)
        {
            string input = Console.ReadLine() ?? string.Empty;
            
            if (string.IsNullOrWhiteSpace(input) || input.Trim().ToLower() == "exit")
            {
                Console.WriteLine("Додавання елемента скасовано.");
                return false;
            }

            try
            {
                string[] parts = input.Split(',');
                
                if (parts.Length != 5) 
                {
                    throw new Exception("Невірна кількість параметрів.");
                }

                string title = parts[0].Trim();
                string fName = parts[1].Trim();
                string lName = parts[2].Trim();
                int birthYear = int.Parse(parts[3].Trim());
                int pubYear = int.Parse(parts[4].Trim());

                Person author = new Person(fName, lName, new DateTime(birthYear, 1, 1));
                Paper paper = new Paper(title, author, new DateTime(pubYear, 1, 1));

                this.AddPapers(paper);
                Console.WriteLine("Успішно додано!");
                return true;
            }
            catch
            {
                Console.WriteLine("Помилка при вводі даних. Перевірте формат і спробуйте ще раз (або введіть 'exit' для виходу).");
            }
        }
    }
}