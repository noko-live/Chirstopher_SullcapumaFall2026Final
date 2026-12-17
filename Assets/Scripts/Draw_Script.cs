using UnityEngine;

public class Draw_Script : MonoBehaviour
{
    public Camera cameraObject;
    public GameObject brush;
    public GameObject brushParent;

    LineRenderer currentLineRenderer;

    Vector3 lastPos;


    private void Update()
    {
        Draw();
    }

    void Draw()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            CreateBrush();
        }
        if (Input.GetKey(KeyCode.Mouse0))
        {
            Vector3 mousePos = cameraObject.ScreenToWorldPoint(Input.mousePosition);
            if(mousePos != lastPos)
            {
                AddAPoint(mousePos);
                lastPos = mousePos;
            }
        }
        else
        {
            currentLineRenderer = null;
        }
    }


    void CreateBrush()
    {
        GameObject brushInstance = Instantiate(brush);
        brushInstance.transform.SetParent(brushParent.gameObject.transform);
        currentLineRenderer = brushInstance.GetComponent<LineRenderer>();

        Vector3 mousePos = cameraObject.ScreenToWorldPoint(Input.mousePosition);
        currentLineRenderer.SetPosition(0, mousePos);
        currentLineRenderer.SetPosition(1, mousePos);
    }


    void AddAPoint(Vector3 pointPos)
    {
        currentLineRenderer.positionCount++;
        int positionIndex = currentLineRenderer.positionCount - 1;
        currentLineRenderer.SetPosition(positionIndex, pointPos);
    }

}
