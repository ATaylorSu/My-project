using UnityEngine;

public class PhotoReplacement : MonoBehaviour
{
    // 声明“公共GameObject变量”，用于在Inspector中引用目标对象
    public GameObject originalAnimGroup;
    public GameObject replacementPhoto;

    public void ReplaceWithPhoto()
    {
        originalAnimGroup.SetActive(false);
        replacementPhoto.SetActive(true);
    }
}