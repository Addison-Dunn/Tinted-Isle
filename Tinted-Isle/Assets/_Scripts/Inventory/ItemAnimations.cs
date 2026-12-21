using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class ItemAnimations : MonoBehaviour
{
    [SerializeField] AnimationCurve _bounce;
    [SerializeField] AnimationCurve _shrink;
    public async Task DropItem(float magnitude, float duration)
    {
        Vector2 startPos = transform.position;
        Vector2 endPos = startPos + Random.insideUnitCircle * magnitude;

        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f).Evaluate(t);

            transform.position = Vector2.Lerp(startPos, endPos, t);
            await Awaitable.NextFrameAsync();
        }
        transform.position = endPos;
        await Awaitable.WaitForSecondsAsync(0.2f);
    }

    public async Task SendToContainerLerped(InventorySlot targetSlot, float duration, bool sendingToHotbarSlot)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -3);
        Vector3 startPos = transform.position;
        Vector3 endPos = targetSlot.transform.position;

        InventoryManager inventory = InventoryManager.Instance;

        if (!inventory.IsInventoryOpen && !sendingToHotbarSlot)
        {
            endPos = inventory.SendToHiddenInventoryPos;
        }
        startPos.z = -2.25f;
        endPos.z = -2.25f;

        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f).Evaluate(t);

            transform.position = Vector3.Lerp(startPos, endPos, t);
            await Awaitable.EndOfFrameAsync();
        }
        transform.position = endPos;
    }

    public async Task SendItemToInventoryEffect(float duration, bool targetIsHotbar)
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale;
            if (!InventoryManager.Instance.IsInventoryOpen && !targetIsHotbar)
            {
                scale = _shrink.Evaluate(t);
            }
            else
            {
                scale = _bounce.Evaluate(t);
            }
            transform.localScale = new Vector3(scale, scale, scale);
            await Awaitable.EndOfFrameAsync();
        }

        transform.localScale = new Vector3(1, 1, 1);
    }
}
