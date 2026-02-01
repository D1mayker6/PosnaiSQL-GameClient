using UnityEngine;

namespace LevelObjects
{
    public class SqlBrick : MonoBehaviour
    {
        [SerializeField] private string _sqlOperator;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                gameObject.SetActive(false);
        }
        
        public static SqlBrick Create(SqlBrick prefab, string sqlOperator)
        {
            var brick = Instantiate(prefab);
            brick.Initialize(sqlOperator);
            return brick;
        }

        private void Initialize(string sqlOperator)
        {
            _sqlOperator = sqlOperator;
        }

        public string PrintOperator()
        {
            return _sqlOperator;
        }
    }
}
