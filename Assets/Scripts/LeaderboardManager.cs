using Firebase.Database;
using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    public Transform leaderboardContainer;
    public GameObject leaderboardEntryPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        // Suscribirse a cambios en la base de datos para actualizar la tabla
        FirebaseDatabase.DefaultInstance
            .GetReference("users").OrderByChild("score").LimitToLast(5)
            .ValueChanged += HandleValueChanged;
    }

    void HandleValueChanged(object sender, ValueChangedEventArgs args)
    {
        DataSnapshot snapshot = args.Snapshot;

        if (snapshot.Exists)
        {
            // Limpiar la tabla actual
            foreach (Transform child in leaderboardContainer)
            {
                Destroy(child.gameObject);
            }

            var usersLeaderBoard = (Dictionary<string, object>)snapshot.Value;
            
            // Firebase devuelve los datos sin ordenar en el diccionario, necesitamos ordenarlos manualmente
            List<KeyValuePair<string, object>> sortedList = new List<KeyValuePair<string, object>>(usersLeaderBoard);
            sortedList.Sort((x, y) => {
                var objX = (Dictionary<string, object>)x.Value;
                var objY = (Dictionary<string, object>)y.Value;
                int scoreX = objX.ContainsKey("score") ? Convert.ToInt32(objX["score"]) : 0;
                int scoreY = objY.ContainsKey("score") ? Convert.ToInt32(objY["score"]) : 0;
                return scoreY.CompareTo(scoreX); // Descendente
            });

            foreach (var userDoc in sortedList)
            {
                var userObject = (Dictionary<string, object>)userDoc.Value;
                string username = userObject.ContainsKey("username") ? userObject["username"].ToString() : "Jugador";
                string score = userObject.ContainsKey("score") ? userObject["score"].ToString() : "0";

                // Crear elemento de UI
                GameObject entry = Instantiate(leaderboardEntryPrefab, leaderboardContainer);
                entry.SetActive(true);
                entry.GetComponent<TMP_Text>().text = $"{username} - {score} pts";
            }
        }
    }

    public void SaveScore(int finalScore)
    {
        if (AuthManager.Instance.user != null)
        {
            string userId = AuthManager.Instance.user.UserId;
            DatabaseReference dbRef = FirebaseDatabase.DefaultInstance.GetReference("users").Child(userId).Child("score");
            
            dbRef.GetValueAsync().ContinueWith(task => {
                if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    if (snapshot.Exists)
                    {
                        int currentHighScore = Convert.ToInt32(snapshot.Value);
                        if (finalScore > currentHighScore)
                        {
                            dbRef.SetValueAsync(finalScore);
                        }
                    }
                    else
                    {
                        dbRef.SetValueAsync(finalScore);
                    }
                }
            });
        }
    }
}
