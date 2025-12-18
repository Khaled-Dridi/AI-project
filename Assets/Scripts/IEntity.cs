using UnityEngine;
public interface IEntity
{
    public static void InitEntity(IEntity entity)
    {
        GameManager.Instance.OnUpdate += entity.OnUpdate;
        GameManager.Instance.OnFixedUpdate += entity.FixedUpdate;
    }

    public void OnUpdate()
    {

    }

    public void FixedUpdate()
    {

    }
    public static void CleanUp(IEntity entity)
    {
        Debug.Log("Entity destroyed, unsubscribing from GameManager events.");
        GameManager.Instance.OnUpdate -= entity.OnUpdate;
        GameManager.Instance.OnFixedUpdate -= entity.FixedUpdate;
    }
}