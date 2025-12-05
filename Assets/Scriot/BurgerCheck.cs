using UnityEngine;
public class BurgerCheck : MonoBehaviour
{
    [Header("»нгредиенты дл€ „избургера")]
    [SerializeField] private bool огурец;
    [SerializeField] private bool сыр;
    [SerializeField] private bool кетчуп;
    [SerializeField] private bool котлета;
    [Header("»нгредиенты дл€ Ѕиг ћака")]
    [SerializeField] private bool специальный—оус;
    [SerializeField] private bool булочка— унжутом;
    [SerializeField] private bool две отлеты;
    private void Start()
    {
        string result = CheckBurger();

        if (result != null)
        {
            Debug.Log("√отово! ¬аш бургер: " + result);
        }
        else
        {
            Debug.Log("“акого бургера не существует (либо лишние ингредиенты, либо чего-то не хватает).");
        }
    }
    private string CheckBurger()
    {
        if (огурец && сыр && кетчуп && котлета && !специальный—оус && !булочка— унжутом && !две отлеты)
        {
            return "чизбургер";
        }
        if (специальный—оус && булочка— унжутом && две отлеты && !огурец && !сыр && !кетчуп && !котлета)
        {
            return "биг мак";
        }
       
        return null;
    }
}