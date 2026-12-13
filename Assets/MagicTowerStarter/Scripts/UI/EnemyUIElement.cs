using UnityEngine;
using UnityEngine.UI;
using UnityGameStarter.UI;

public class EnemyUIElement : UIBehaviour
{
    [SerializeField] private Image image;

    public MotaEnemy Enemy { private get; set; }

    public override void OnOpened()
    {
        if (!Enemy) return;

        var elements = GetComponentsInChildren<EnemyAttributeUI>();

        if (image)
            image.sprite = Enemy.gameObject.GetComponentInChildren<SpriteRenderer>().sprite;

        foreach (var element in elements)
            element.SetText(Enemy);
    }

    public override void OnClosed() 
    {
        image.sprite = null;
    }
}