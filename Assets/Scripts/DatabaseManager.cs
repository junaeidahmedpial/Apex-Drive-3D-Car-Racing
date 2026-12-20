using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SQLite;
using UnityEngine;

public class Player
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Username { get; set; }

    [NotNull]
    public string PasswordHash { get; set; }
}

public class RaceRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int PlayerId { get; set; }

    [NotNull]
    public string TrackName { get; set; }

    public float BestLapSeconds { get; set; }
    public int BestPosition { get; set; }
}

public class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance { get; private set; }
    private SQLiteConnection db;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        string dbPath = Path.Combine(Application.persistentDataPath, "ApexDrive.db");
        db = new SQLiteConnection(dbPath);
        db.CreateTable<Player>();
        db.CreateTable<RaceRecord>();

        Debug.Log("SQLite DB ready at: " + dbPath);
    }

    public bool Register(string username, string password, out string error)
    {
        username = username.Trim();
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            error = "Username and password are required.";
            return false;
        }

        if (db.Table<Player>().FirstOrDefault(p => p.Username == username) != null)
        {
            error = "Username already exists.";
            return false;
        }

        var player = new Player
        {
            Username = username,
            PasswordHash = HashPassword(username, password)
        };
        db.Insert(player);
        PlayerSession.SetPlayer(player.Id, player.Username);

        error = string.Empty;
        return true;
    }

    public bool Login(string username, string password, out string error)
    {
        username = username.Trim();
        string hash = HashPassword(username, password);

        var player = db.Table<Player>().FirstOrDefault(
            p => p.Username == username && p.PasswordHash == hash);

        if (player == null)
        {
            error = "Invalid username or password.";
            return false;
        }

        PlayerSession.SetPlayer(player.Id, player.Username);
        error = string.Empty;
        return true;
    }

    public void SaveBestLap(string trackName, float lapSeconds, int finishPosition)
    {
        if (!PlayerSession.IsLoggedIn || lapSeconds <= 0f) return;

        var existing = db.Table<RaceRecord>().FirstOrDefault(
            r => r.PlayerId == PlayerSession.CurrentPlayerId && r.TrackName == trackName);

        if (existing == null)
        {
            db.Insert(new RaceRecord
            {
                PlayerId = PlayerSession.CurrentPlayerId,
                TrackName = trackName,
                BestLapSeconds = lapSeconds,
                BestPosition = finishPosition
            });
        }
        else
        {
            bool updated = false;
            if (lapSeconds < existing.BestLapSeconds)
            {
                existing.BestLapSeconds = lapSeconds;
                updated = true;
            }
            if (finishPosition > 0 && finishPosition < existing.BestPosition)
            {
                existing.BestPosition = finishPosition;
                updated = true;
            }
            if (updated) db.Update(existing);
        }
    }

    public float GetBestLap(string trackName)
    {
        if (!PlayerSession.IsLoggedIn) return -1f;

        var existing = db.Table<RaceRecord>().FirstOrDefault(
            r => r.PlayerId == PlayerSession.CurrentPlayerId && r.TrackName == trackName);

        return existing != null ? existing.BestLapSeconds : -1f;
    }

    public List<RaceRecord> GetTopTimes(string trackName, int limit = 5)
    {
        return db.Table<RaceRecord>()
            .Where(r => r.TrackName == trackName)
            .OrderBy(r => r.BestLapSeconds)
            .Take(limit)
            .ToList();
    }

    private string HashPassword(string username, string password)
    {
        using var sha = SHA256.Create();
        byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(username.ToLower() + ":" + password));
        var sb = new StringBuilder();
        foreach (byte b in bytes) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            db?.Close();
            db?.Dispose();
        }
    }
}