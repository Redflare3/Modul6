using System;
using System.Diagnostics.Contracts;
public class SayaMusicTrack{
    private int id;
    public string title;
    private int playCount;
    public SayaMusicTrack(string title){
        if (title == null) throw new ArgumentNullException(nameof(title));
        if (title.Length > 200) throw new ArgumentException("title length must be <= 200", nameof(title));
        this.title = title;
        this.playCount = 0;

        Random rand1 = new Random();
        this.id = rand1.Next(10000, 99999);

        this.playCount = 0;
    }
    public void increasePlayCount(int count){
        if (count > 250000000) throw new ArgumentOutOfRangeException(nameof(count));
        try
        {
            checked {this.playCount += count; }
            
        }
        catch(OverflowException) {
            Console.WriteLine("Melebihi batas playcount");
        }
    }
    public void PrintTrackDetails(){
        Console.WriteLine($"Track {id} Judul    : {title}");
    }
    public int getPlayCount(){
        return playCount;
    }
}
public class SayaMusicUser{
    private int id;
    public string Username;
    private List<SayaMusicTrack> uploadedTracks;

    public SayaMusicUser(string username){
        if (Username == null) throw new ArgumentNullException(nameof(Username));
        if (Username.Length > 200) throw new ArgumentException("title length must be <= 200", nameof(Username));
        this.Username = username;
        this.uploadedTracks = new List<SayaMusicTrack>();
        Random rand = new Random();
        this.id = rand.Next(10000, 99999);
    }
    public void addTrack(SayaMusicTrack track){
        uploadedTracks.Add(track);
    }
    public void PrintAllTracks(){
        Console.WriteLine($"User: {Username}'s Playlist:");
        Contract.Ensures(this.uploadedTracks.Count <= 8);
        foreach (var track in uploadedTracks)
        {
            track.PrintTrackDetails();
        }
    }

    public int getTotalPlayCount(){
        int totalPlayCount = 0;
        foreach (SayaMusicTrack track in uploadedTracks)
        {
            totalPlayCount += track.getPlayCount();
        }
        return totalPlayCount;

    }
    public List<SayaMusicTrack> getUploadedTracks()
    {
        return uploadedTracks;
    }
}


class Program{
    static void Main(string[] args){
        try
        {
            SayaMusicUser user1 = new SayaMusicUser("Muhammad Zaki");

            for (int i = 0; i < 10; i++)
            {
                SayaMusicTrack track = new SayaMusicTrack($"Song {i + 1}");
                Random random = new Random();
                int cnt = random.Next(1, 10);
                track.increasePlayCount(cnt);
                user1.addTrack(track);
            }

            List<SayaMusicTrack> uploadedTracks = user1.getUploadedTracks();

            user1.PrintAllTracks();
            Console.WriteLine($"Total Play Count: {user1.getTotalPlayCount()}");
            Console.WriteLine();
            foreach (SayaMusicTrack track in uploadedTracks)
            {
                Console.WriteLine($"Review Lagu {track.title} oleh {user1.Username}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[KONTRAK DILANGGAR]: {ex.Message}");
        }
    }
    }


