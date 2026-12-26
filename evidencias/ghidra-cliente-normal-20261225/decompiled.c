
/* FUNCTION 140c023d0 FUN_140c023d0 */

ulonglong FUN_140c023d0(int *param_1,int param_2,undefined4 *param_3)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  ulonglong in_RAX;
  undefined4 *puVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined4 *puVar9;
  longlong lVar10;
  
  if ((param_2 < 0) || (*param_1 <= param_2)) {
    return in_RAX & 0xffffffffffffff00;
  }
  uVar6 = 0;
  uVar7 = 0;
  param_2 = param_2 * 0x14;
  puVar5 = (undefined4 *)-(*(longlong *)(param_1 + 4) - *(longlong *)(param_1 + 2) >> 0x3f);
  if ((ulonglong)(longlong)param_2 <
      (ulonglong)((*(longlong *)(param_1 + 4) - *(longlong *)(param_1 + 2)) / 0x18)) {
    lVar10 = (longlong)param_2 * 0x18 - (longlong)param_3;
    uVar8 = uVar6;
    puVar9 = param_3;
    do {
      uVar7 = (uint)uVar6;
      if (0x13 < (longlong)uVar8) break;
      lVar1 = *(longlong *)(param_1 + 2);
      param_2 = param_2 + 1;
      uVar7 = uVar7 + 1;
      uVar6 = (ulonglong)uVar7;
      uVar8 = uVar8 + 1;
      puVar5 = (undefined4 *)((longlong)puVar9 + lVar1 + lVar10);
      uVar2 = puVar5[1];
      uVar3 = puVar5[2];
      uVar4 = puVar5[3];
      *puVar9 = *puVar5;
      puVar9[1] = uVar2;
      puVar9[2] = uVar3;
      puVar9[3] = uVar4;
      *(undefined8 *)(puVar9 + 4) = *(undefined8 *)((longlong)puVar9 + lVar1 + lVar10 + 0x10);
      puVar9 = puVar9 + 6;
      puVar5 = (undefined4 *)(longlong)param_2;
    } while (puVar5 < (undefined4 *)
                      ((*(longlong *)(param_1 + 4) - *(longlong *)(param_1 + 2)) / 0x18));
  }
  lVar10 = (longlong)(int)uVar7;
  if (lVar10 < 0x14) {
    puVar5 = param_3 + lVar10 * 6 + 1;
    lVar10 = 0x14 - lVar10;
    do {
      *(undefined8 *)(puVar5 + 3) = 0;
      *puVar5 = 0xffffffff;
      puVar5[-1] = 0;
      puVar5[1] = 0;
      puVar5 = puVar5 + 6;
      lVar10 = lVar10 + -1;
    } while (lVar10 != 0);
  }
  return CONCAT71((int7)((ulonglong)puVar5 >> 8),1);
}



/* FUNCTION 140c038f0 FUN_140c038f0 */

void FUN_140c038f0(longlong param_1,undefined4 param_2)

{
  char cVar1;
  
  cVar1 = FUN_140c023d0(param_1 + 0x3e0,param_2,param_1 + 0x1f0);
  if (cVar1 != '\0') {
    *(undefined4 *)(param_1 + 0x3d4) = param_2;
  }
  return;
}



/* FUNCTION 140d67120 FUN_140d67120 */

undefined8 FUN_140d67120(void)

{
  return DAT_141becd78;
}


