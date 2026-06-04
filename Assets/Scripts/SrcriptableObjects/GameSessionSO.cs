using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSessionData", menuName = "Game/GameSessionSO")]
public class GameSessionSO : ScriptableObject
{
    [SerializeField] private string _googleSheetUrl;
    [SerializeField] private List<ShowOption> _options = new();
    [SerializeField] private ShowOption _currentOption;
    [SerializeField] private List<string> _sqlOperators = new();

    public string GoogleSheetUrl => _googleSheetUrl;
    public List<ShowOption> Options => _options;
    public ShowOption CurrentOption => _currentOption;
    public List<string> SqlOperators => _sqlOperators;

    public void Setup(string googleSheetUrl, List<ShowOption> options, ShowOption currentOption)
    {
        _googleSheetUrl = googleSheetUrl;
        _options = options ?? new List<ShowOption>();
        _currentOption = currentOption;
        _sqlOperators = new List<string>();
    }

    public void SetSqlOperators(List<string> operators)
    {
        _sqlOperators = operators ?? new List<string>();
    }

    public void Clear()
    {
        _googleSheetUrl = null;
        _options = new List<ShowOption>();
        _currentOption = null;
        _sqlOperators = new List<string>();
    }

    private void OnDisable()
    {
        Clear();
    }
}