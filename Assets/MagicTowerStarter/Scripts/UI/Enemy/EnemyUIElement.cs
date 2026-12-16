using UnityEngine;
using UnityEngine.UI;

public class EnemyUIElement : MonoBehaviour
{
    [SerializeField] private Image image;
    private bool _refreshed = false;

    public MotaEnemy Enemy { private get; set; }

    private void Update()
    {
        Refresh();
    }

    private void Refresh() 
    {
        if (!enabled || _refreshed || !Enemy) return;

        var elements = GetComponentsInChildren<IEnemyAttributeUI>();

        if (image)
            image.sprite = Enemy.gameObject.GetComponentInChildren<SpriteRenderer>().sprite;

        foreach (var element in elements)
            element.SetText(Enemy);

        _refreshed = true;
    }

    private void OnDisable()
    {
        _refreshed = false;
    }
}