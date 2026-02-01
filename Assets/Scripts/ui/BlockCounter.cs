using Management;
using UnityEngine;
using UnityEngine.UI;

namespace ui
{
    public class BlockCounter : MonoBehaviour
    {
        private Text _text;

        [SerializeField] private Player _player;

        private void Awake()
        {
            _text = GetComponentInChildren<Text>();
            _player.OnCountChanged += ChangeCounter;
        }

        private void Start()
        {
            LevelManager.Instance.OnDataLoaded += ChangeCounter;
        }

        private void ChangeCounter()
        {
            if (SqlBricksManager.TotalCount == 0) 
                return;
            
            var playersBlocks = _player.BlocksCount;
            _text.text = $"{playersBlocks}/{SqlBricksManager.TotalCount}";
        }
    }
}
