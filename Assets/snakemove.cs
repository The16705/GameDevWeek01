using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snakemove : MonoBehaviour
{   
 public float turnSpeed = 1f;
 public float speed = 2f;
 [SerializeField] GameObject buntut;
 private Transform curr;
 private Transform prev;
 public static List<Transform> added = new List<Transform>();
 private float dis = 0.1f;
 private Vector3 newpos;
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
    this.transform.Translate(Vector3.forward * Time.deltaTime * speed, Space.Self);
    float h = Input.GetAxis("Horizontal");
    this.transform.Rotate(Vector3.up * h * turnSpeed * Time.deltaTime);
    buntutmove();

    }

    public void tambah_panjang_snake(){
       if(added.Count < 1){
        Vector3 newpos = this.transform.position;
       } else{
        Vector3 newpos = added[added.Count-1].transform.position;
       }
       GameObject newbuntut = Instantiate(buntut, newpos, Quaternion.identity);
       added.Add(newbuntut.transform);

    }   

    private void buntutmove (){
        added[0].transform.position = Vector3.Lerp(added[0].transform.position, this.transform.position, Time.deltaTime * speed);
        added[0].transform.rotation = Quaternion.Slerp(added[0].transform.rotation, this.transform.rotation, Time.deltaTime * turnSpeed);
        for(int i = 1; i<added.Count;i++){
            added[i].transform.position = Vector3.Lerp(added[i].transform.position, added[i-1].transform.position, Time.deltaTime * speed);
            added[i].rotation = Quaternion.Slerp(added[i].transform.rotation, added[i-1].transform.rotation, Time.deltaTime * turnSpeed);
        }
    }
}
