
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PrefabData<T> : MonoClassBase where T : MonoClassBase,IObjectPool
{
    [SerializeField] private List<ObjectData<T>> objList = new List<ObjectData<T>>();

    public abstract string GetFileName();

    public T GetPrefabByName(string name)
    {
        foreach (ObjectData<T> objInList in objList)
        {
            if(objInList.objectData == null) continue;
            if (objInList.objectData.GetObjectName() == name) return objInList.objectData;
        }
        return null;
    }
    public T GetRandomPrefab()
    {
        int index = Random.Range(0, objList.Count);  
        return objList[index].objectData;
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadObjData();
    }

    private void LoadObjData()
    {
        if (objList.Count > 0) return;
        ObjectData<T>[] objArray = Resources.LoadAll<ObjectData<T>>(GetFileName());
        objList = new List<ObjectData<T>>(objArray);
    }
}
