using Management;
using UnityEngine;
using UnityEngine.UI;

namespace ui
{
    public class BlockCounter : MonoBehaviour
    {
        private Text _text;
        [SerializeField] private Player _player;
        private SqlBricksManager _bricksManager;

        private void Awake()
        {
            _text = GetComponentInChildren<Text>();
            _player.OnCountChanged += ChangeCounter;
        }

        private void Start()
        {
            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.OnDataLoaded += FindBricksManager;
            }
        }

        private void FindBricksManager()
        {
            _bricksManager = FindObjectOfType<SqlBricksManager>();
            if (_bricksManager == null)
            {
                Debug.LogError("SqlBricksManager не найден!");
                return;
            }
            ChangeCounter(); 
        }

        private void ChangeCounter()
        {
            if (_bricksManager == null)
            {
                FindBricksManager();
                if (_bricksManager == null) return;
            }

            var playersBlocks = _player.BlocksCount;
            _text.text = $"{playersBlocks}/{_bricksManager.TotalCount}";
        }
    }
}