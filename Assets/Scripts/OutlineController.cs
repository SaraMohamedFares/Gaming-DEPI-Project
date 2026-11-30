
using UnityEngine;

public class OutlineController : MonoBehaviour
{
    [Header("Outline Settings")]

    [SerializeField]
    private MeshRenderer targetRenderer;

    [SerializeField]
    private Material outlineMaterial;

    [SerializeField]
    [Range(-0.001f, 10f)]
    private float outlineWidth = 0.4f;


    private GameObject outlineObject;
    private Material runtimeOutlineMaterial;


    private void Awake()
    {
        if (targetRenderer == null)
        {
            Debug.LogWarning(
                "Outline: Target Renderer is missing on " + gameObject.name
            );
            return;
        }

        if (outlineMaterial == null)
        {
            Debug.LogWarning(
                "Outline: Material is missing on " + gameObject.name
            );
            return;
        }

        MeshFilter filter =
            targetRenderer.GetComponent<MeshFilter>();

        if (filter == null || filter.sharedMesh == null)
        {
            Debug.LogWarning(
                "Outline: MeshFilter or Mesh is missing on "
                + targetRenderer.name
            );
            return;
        }

        outlineObject = new GameObject(
            targetRenderer.name + "_Outline"
        );

        outlineObject.transform.SetParent(
            targetRenderer.transform,
            false
        );

        outlineObject.transform.localPosition = Vector3.zero;
        outlineObject.transform.localRotation = Quaternion.identity;
        outlineObject.transform.localScale = Vector3.one;

        MeshFilter outlineFilter =
            outlineObject.AddComponent<MeshFilter>();

        outlineFilter.sharedMesh = filter.sharedMesh;

        runtimeOutlineMaterial =
            new Material(outlineMaterial);

        runtimeOutlineMaterial.SetFloat(
            "OutlineWidth",
            outlineWidth
        );

        MeshRenderer outlineRenderer =
            outlineObject.AddComponent<MeshRenderer>();

        outlineRenderer.sharedMaterial =
            runtimeOutlineMaterial;

        outlineRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        outlineRenderer.receiveShadows = false;

        outlineObject.SetActive(false);

    }


    public void SetHighlighted(bool highlighted)
    {
        if (outlineObject == null || targetRenderer == null)
            return;

        outlineObject.SetActive(
            highlighted && targetRenderer.enabled
        );
    }


    private void OnDestroy()
    {
        if (outlineObject != null)
        {
            Destroy(outlineObject);
        }

        if (runtimeOutlineMaterial != null)
        {
            Destroy(runtimeOutlineMaterial);
        }
    }

    private void OnValidate()
    {
        if (runtimeOutlineMaterial != null)
        {
            runtimeOutlineMaterial.SetFloat(
                "OutlineWidth",
                outlineWidth
            );
        }
    }

}
