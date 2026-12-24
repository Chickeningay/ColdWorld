using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Builder : MonoBehaviour
{
    public int BlockReserve;
    private Vector3 rayPos;
    private Vector3 removePos;
    public GameObject hollowObject;
    public List<GameObject> prefabs;
    public raycaster cam;
    public InputActionAsset inputActionAsset;
    public int chosenAction;
    private InputAction _m0;
    private InputAction _m1;
    Color baseMat;
    public HashSet<Vector3Int> placedBlocks = new HashSet<Vector3Int>();
    public List<GameObject> placedGenerators = new List<GameObject>();
    public List<GameObject> placedLights = new List<GameObject>();

    public Material removeMat;
    public Material placeMat;

    private InputAction numberInput;
    private WireDraw wireDraw;

    // The player's collider. Left empty, it's found automatically from the FirstPersonMovement object.
    public Collider playerCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCollider == null)
        {
            var player = FindFirstObjectByType<FirstPersonMovement>();
            if (player != null)
                playerCollider = player.GetComponent<Collider>();
        }

        numberInput = inputActionAsset.FindAction("Player/Digits");
        _m0 = inputActionAsset.FindAction("Player/Attack");
        _m1 = inputActionAsset.FindAction("Player/Cancel");
        wireDraw = GetComponent<WireDraw>();
    }
   
    private Vector3 GetBlockPlacement(RaycastHit hit)
    {
        Vector3 blockCenter = hit.transform.position;
        Vector3 relativePosition = hit.point - blockCenter;

        // Prioritize the top face if we're close enough to it
        if (relativePosition.y > 0.35f)
            return blockCenter + Vector3.up;

        // Otherwise determine the closest side
        if (Mathf.Abs(relativePosition.x) > 0.49f)
            return blockCenter + new Vector3(
                Mathf.Sign(relativePosition.x), 0, 0);

        if (Mathf.Abs(relativePosition.y) > 0.49f)
            return blockCenter + new Vector3(
                0, Mathf.Sign(relativePosition.y), 0);

        if (Mathf.Abs(relativePosition.z) > 0.49f)
            return blockCenter + new Vector3(
                0, 0, Mathf.Sign(relativePosition.z));

        return blockCenter;
    }

    // True if a block at this position would overlap the player's collider (uses its real shape, not a bounding box).
    private bool OverlapsPlayer(Vector3 position)
    {
        if (playerCollider == null)
            return false;

        foreach (Collider hit in Physics.OverlapBox(position, Vector3.one * 0.49f, Quaternion.identity))
        {
            if (hit == playerCollider)
                return true;
        }
        return false;
    }

    // Update is called once per frame
    void Update()
    {
        if (numberInput.WasPressedThisFrame())
        {
        chosenAction = numberInput.activeControl == null
                ? 0
                : int.Parse(numberInput.activeControl.name);
        }

        // Outlines only show while the wire tool is selected
        if (chosenAction == 5) wireDraw.ShowSelection(cam.rayHitPos.gameObject);
        else                   wireDraw.HideSelection();

        Vector3 realPos = Vector3.zero;

        if (chosenAction == 2)
        {
            var target = cam.removeHitPos.gameObject;

            if (target != null)
            {
                realPos = target.transform.position;
                hollowObject.GetComponent<Renderer>().enabled = true;

                hollowObject.GetComponent<Renderer>().material =
                    removeMat;

                hollowObject.transform.position = realPos;
            }
            else
            {
                hollowObject.GetComponent<Renderer>().enabled = false;
            }
        }
        else if (chosenAction == 5)
        { 
                hollowObject.GetComponent<Renderer>().enabled = false;
        }
        else
        {
            rayPos = cam.rayHitPos.position.point;
            if (cam.rayHitPos.gameObject != null)
            {
                hollowObject.GetComponent<Renderer>().enabled = true;
                
                if (cam.rayHitPos.gameObject.layer ==
                    LayerMask.NameToLayer("Removable"))
                {
                    realPos = GetBlockPlacement(cam.rayHitPos.position);
                }
                else
                {
                    // Step half a block out from the surface we hit, then snap to the grid.
                    // This lands on a whole number as long as the ground surface sits at a half-integer height (e.g. y = 0.5).
                    RaycastHit groundHit = cam.rayHitPos.position;
                    realPos = Vector3Int.RoundToInt(groundHit.point + groundHit.normal * 0.5f);
                }
    
            }
            else
            {
                hollowObject.GetComponent<Renderer>().enabled = false;
            }
            
            hollowObject.GetComponent<Renderer>().material =
                placeMat;
            hollowObject.transform.position = realPos;
        }

        if (_m1.WasPressedThisFrame())
        {
            if (chosenAction == 5)
            {
                wireDraw.CancelSelection();
            }
        }
        if (_m0.WasPressedThisFrame())
        {
            if (chosenAction == 2)
            {
                if (cam.removeHitPos.gameObject)
                {
                    GameObject block = cam.removeHitPos.gameObject;
                    switch (block.gameObject.GetComponent<BlockType>().type)
                    {
                        case Type.Metal:
                            placedBlocks.Remove(Vector3Int.RoundToInt(block.transform.position));
                            placedGenerators.RemoveAll(gen => gen == null);
                            
                            foreach (var gen in new List<GameObject>(placedGenerators))
                            {
                                if (gen != null)
                                    gen.GetComponent<GeneratorScript>().Refresh();
                            }
                            break;
                        case Type.Light:
                            placedLights.Remove(block);
                            break;
                        case Type.Generator:
                        {
                            placedGenerators.Remove(block);
                            placedLights.RemoveAll(light => light == null);
                 

                            break;
                        }
                    }
                    Destroy(block);

                    cam.removeHitPos.gameObject = null;
                    
                    BlockReserve++;
                    
                }
            }

            else if (chosenAction == 5)
            {
                GameObject target = cam.rayHitPos.gameObject;
                if (target != null
                    && target.TryGetComponent(out BlockType blockType)
                    && blockType.type != Type.Metal)
                {
                    wireDraw.PlacePoint(target);
                }
            }
            else
            {
                if (BlockReserve > 0
                    && cam.rayHitPos.gameObject != null // aiming at the sky, nothing to build on
                    && !Physics.CheckBox(realPos, Vector3.one * 0.49f,Quaternion.identity, LayerMask.GetMask("Removable"))
                    && !OverlapsPlayer(realPos))
                {
                    var returnObj =Instantiate(prefabs[chosenAction-1], realPos, Quaternion.identity);
                    BlockReserve--;
                    switch (chosenAction)
                    {
                        case 1:
                            placedBlocks.Add(Vector3Int.RoundToInt(realPos));
                            placedGenerators.RemoveAll(gen => gen == null);
                            foreach (var gen in new List<GameObject>(placedGenerators))
                            {
                                if (gen != null)
                                    gen.GetComponent<GeneratorScript>().Refresh();
                            }
                            break;
                        case 3:
                            placedLights.Add(returnObj);
                            returnObj.GetComponent<BlockType>().type = Type.Light;
                            
                            break;
                        case 4:
                        {
                            placedGenerators.Add(returnObj);
                            returnObj.GetComponent<BFS>().builder = this;
                            returnObj.GetComponent<BlockType>().type = Type.Generator;
                            placedLights.RemoveAll(light => light == null);
                            
                           
                            break;
                        }
                    }
                }
            }
            

        }
    }
}
