using UnityEngine;
public class Rotate : MonoBehaviour
{
 // Object around which this object will rotate
 public Transform target;
 // Speed of rotation or revolution
 public int speed;
 void Update()
 {
 transform.RotateAround(
 target.position,
 target.up,
 speed * Time.deltaTime
 );
 }
} 