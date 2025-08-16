using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletAttributes", menuName = "ScriptableObjects/Bullet", order = 1)]
public class BulletAttributes : ScriptableObject
{
    public GameObject bulletModel;
    public float speed;
    public LayerMask whatIsCollidable;
}
