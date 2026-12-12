using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.TextCore.Text;

public class ChainSpawner : MonoBehaviour
{
    public GameObject chainLinkPrefab, hookObject;
    public List<GameObject> chainLinks;
    [FormerlySerializedAs("Hand")] public GameObject SpoolStart;

    public int linkCount = 15;

    public Color stringCol = Color.white;

    public float linkSpacing = -0.2f;

    private Rigidbody previousLink;
    public float linkScaleMultiplier = 0.5f;
    
    private LineRenderer renderer;
    private CharacterJoint pastJoint;

    private bool shootRope = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = gameObject.AddComponent<LineRenderer>();
        //findLinkSpacing();
        //GetLinkCount(hookObject);
        //CreateChain(hookObject);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        if (shootRope)
        {
            DrawLine();
        }
    }

    public void DrawLine()
    {
       
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.SetColor("_Color", stringCol);
        renderer.startWidth = 0.02f;
        renderer.endWidth = 0.4f;
        var positions = new Vector3[] {this.transform.position, hookObject.transform.position};
        renderer.SetPositions(positions);
    }

    public void setHookObject(GameObject hookObject)
    {
        this.hookObject = hookObject;
        
    }

    private void findLinkSpacing()
    {
        var tempLink = Instantiate(chainLinkPrefab);
        Bounds bounds = tempLink.GetComponent<BoxCollider>().bounds;
        linkSpacing = bounds.max.z * 2f;
        Debug.Log(bounds);
        Destroy(tempLink);
    }
    private void GetLinkCount(GameObject EndPoint)
    {
        float distance = Vector3.Distance(SpoolStart.transform.position, EndPoint.transform.position);
        linkCount = Mathf.CeilToInt(distance / linkSpacing);
    }
    private void CreateChain(GameObject EndPoint)
    {
        var source = Instantiate(new GameObject(), Vector3.zero, Quaternion.identity);
        source.name = "Chain";
        source.transform.parent = this.transform;
        Vector3 previousPoint = SpoolStart.transform.position;
        if (linkCount >= 1000)
        {
            Debug.Log("Too many chains at the same time");
            Debug.Log(chainLinks.Count);
            Application.Quit();
            return;
        }
        for (int i = 0; i < linkCount; i++)
        {
            var newPoint = Vector3.MoveTowards(previousPoint, EndPoint.transform.position, linkSpacing);
                GameObject link = Instantiate(chainLinkPrefab, 
                newPoint,
                Quaternion.identity);
            chainLinks.Add(link);
            var jointsInLink = link.GetComponents<CharacterJoint>();
            var beginningLink = jointsInLink[0];
            var endingLink = jointsInLink[1];
            Rigidbody linkRb = link.GetComponent<Rigidbody>();
            link.name = "Link " + i;
            link.transform.parent = source.transform;

            if (i == 0) //First link
            {
                linkRb.isKinematic = true;
                beginningLink.connectedBody = SpoolStart.GetComponent<Rigidbody>();
                pastJoint = endingLink;
            } else if (i == linkCount - 1) //Last Chainlink
            {
                beginningLink.connectedBody = pastJoint.GetComponent<Rigidbody>();
                endingLink.connectedBody = hookObject.GetComponent<Rigidbody>();
                pastJoint = null; 
            }
            else //All in-between chain links
            {
                linkRb.isKinematic = false;
                pastJoint.connectedBody = link.GetComponent<Rigidbody>();
                beginningLink.connectedBody = pastJoint.GetComponent<Rigidbody>();
                pastJoint = endingLink;
            }
            
            previousPoint = newPoint;
            previousLink = linkRb;

        }

    }
    
    private void CreateChain()
    {
        for (int i = 0; i < linkCount; i++)
        {
            GameObject link = Instantiate(chainLinkPrefab, 
                SpoolStart.transform.position + new Vector3(0, 0, i * linkSpacing),
                Quaternion.identity);
            Rigidbody linkRb = link.GetComponent<Rigidbody>();
            CharacterJoint joint = link.GetComponent<CharacterJoint>();

            linkRb.isKinematic = false;
            if (i == 0)
            {
                joint.connectedBody = SpoolStart.GetComponent<Rigidbody>();
                linkRb.isKinematic = true;
                linkRb.useGravity = false;
            }
            else
            {
                
                joint.connectedBody = previousLink;
                joint.anchor = previousLink.transform.position;
                joint.axis = Vector3.forward;
                linkRb.useGravity = true;
            }
            previousLink = linkRb;
        }
    }

    
}
