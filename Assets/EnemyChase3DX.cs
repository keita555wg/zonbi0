using UnityEngine;

public class EnemyChase3DX : MonoBehaviour
{
    public Transform target;          // Player ������
    public float moveSpeed = 3f;      // �ǐՃX�s�[�h
    public float stopDistance = 1.2f; // �߂Â������h�~
    public bool faceTarget = true;    // ������ς���

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // target���ݒ�Ȃ� Player �^�O��T���i�C�Ӂj
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    void FixedUpdate()
    {
        if (target == null) return;

        float dx = target.position.x - transform.position.x;
        float absDx = Mathf.Abs(dx);

        float vx = 0f;

        if (absDx > stopDistance)
        {
            vx = Mathf.Sign(dx) * moveSpeed;  // �E�Ȃ�+�A���Ȃ�-
        }

        // X���������������iY�͏d��/�W�����v�ȂǁAZ�͌Œ�j
        rb.linearVelocity = new Vector3(vx, rb.linearVelocity.y, 0);

        if (faceTarget && vx != 0)
        {
            // �����ڂ����E���]�i�X�P�[�������F�G���̃R���C�_�[�ɂ͉e�����ɂ������A�C�ɂȂ�Ȃ�Visual�������]�ɕύX�j
            transform.localScale = new Vector3(vx > 0 ? 1 : -1, 2, 1);
        }
    }
}
