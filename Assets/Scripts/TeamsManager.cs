using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Team
{
    public string name;
    public int score;
    public bool isActive = true;
}

public class TeamsManager : MonoBehaviour
{
    public List<Team> teams;

    int currentSelectedTeam = -1;

    public void SelectTeam(int index)
    {
        if (!teams[index].isActive)
            return;

        currentSelectedTeam = index;
        Debug.Log("Team selected: " + teams[index].name);
    }

    public void ValidateAnswer(bool isCorrect)
    {
        if (currentSelectedTeam == -1)
            return;

        if (isCorrect)
        {
            teams[currentSelectedTeam].score++;
            Debug.Log(teams[currentSelectedTeam].name + " score: " + teams[currentSelectedTeam].score);
        }
        else
        {
            teams[currentSelectedTeam].isActive = false;
            Debug.Log(teams[currentSelectedTeam].name + " eliminated");
        }

        currentSelectedTeam = -1;
    }
}