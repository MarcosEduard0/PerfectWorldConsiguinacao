
/* FUNCTION 1405f8330 FUN_1405f8330 */

undefined8 * FUN_1405f8330(undefined8 *param_1,ulonglong param_2)

{
  *param_1 = 0x1414a2d40;
  if ((param_2 & 1) != 0) {
    func_0x0001412b8a2c(param_1,0x98);
  }
  return param_1;
}



/* FUNCTION 1405f8360 FUN_1405f8360 */

undefined8 * FUN_1405f8360(undefined8 *param_1,ulonglong param_2)

{
  *param_1 = 0x1414a2d40;
  if ((param_2 & 1) != 0) {
    func_0x0001412b8a2c(param_1,0x88);
  }
  return param_1;
}



/* FUNCTION 1405f9940 FUN_1405f9940 */

void FUN_1405f9940(longlong param_1)

{
  longlong lVar1;
  undefined4 uVar2;
  uint uVar3;
  
  uVar2 = GetTickCount();
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x20) + 13000);
  if (lVar1 != 0) {
    uVar3 = func_0x000140d56c80(uVar2,*(undefined4 *)(param_1 + 0x90));
    if ((3000 < uVar3) && (*(char *)(param_1 + 0x88) != '\0')) {
      *(undefined4 *)(lVar1 + 0x41c) = 8;
      func_0x000140f76690(0,0x1414a3170,uVar2,*(undefined4 *)(param_1 + 0x90));
      func_0x000140c037e0(lVar1,*(undefined *)(param_1 + 0x10),1);
      *(undefined4 *)(param_1 + 0x90) = uVar2;
      *(undefined *)(param_1 + 0x88) = 0;
    }
  }
  return;
}



/* FUNCTION 1405f9a30 FUN_1405f9a30 */

void FUN_1405f9a30(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  undefined8 uVar3;
  int iVar4;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x20) + 13000);
  if (lVar1 != 0) {
    if (0 < *(int *)(lVar1 + 0x3d4)) {
      iVar4 = *(int *)(lVar1 + 0x3d4) + -1;
      *(int *)(param_1 + 0x8c) = iVar4;
      cVar2 = func_0x000140c023d0(lVar1 + 0x3e0,iVar4,lVar1 + 0x1f0);
      if (cVar2 != '\0') {
        *(int *)(lVar1 + 0x3d4) = iVar4;
      }
      return;
    }
    lVar1 = **(longlong **)(param_1 + 0x18);
    uVar3 = func_0x0001411674d0(*(longlong **)(param_1 + 0x18),0x2f6);
    (**(code **)(lVar1 + 0xa0))(*(undefined8 *)(param_1 + 0x18),0x141684640,uVar3,0,0xa0ffffff,0,0);
  }
  return;
}



/* FUNCTION 1405f9ac0 FUN_1405f9ac0 */

void FUN_1405f9ac0(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(undefined *)(param_1 + 0x10) = 0;
  *(undefined *)(param_1 + 0x88) = 1;
  lVar1 = **(longlong **)(*(longlong *)(param_1 + 8) + 0x3d0);
  uVar2 = func_0x0001411674d0(*(undefined8 *)(param_1 + 0x18),0x2915);
                    /* WARNING: Could not recover jumptable at 0x0001405f9b13. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(lVar1 + 0x88))(*(undefined8 *)(*(longlong *)(param_1 + 8) + 0x3d0),uVar2);
  return;
}



/* FUNCTION 1405f9b30 FUN_1405f9b30 */

void FUN_1405f9b30(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(undefined *)(param_1 + 0x10) = 1;
  *(undefined *)(param_1 + 0x88) = 1;
  lVar1 = **(longlong **)(*(longlong *)(param_1 + 8) + 0x3d0);
  uVar2 = func_0x0001411674d0(*(undefined8 *)(param_1 + 0x18),0x2915);
                    /* WARNING: Could not recover jumptable at 0x0001405f9b83. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(lVar1 + 0x88))(*(undefined8 *)(*(longlong *)(param_1 + 8) + 0x3d0),uVar2);
  return;
}



/* FUNCTION 1405f9d70 FUN_1405f9d70 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1405f9d70(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined uVar3;
  int iVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 *puVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  int iVar11;
  longlong lVar12;
  int *piVar13;
  longlong lVar14;
  int iVar15;
  int iVar16;
  longlong lVar17;
  int iStackX_8;
  int iStackX_10;
  undefined8 uStackX_18;
  longlong lStackX_20;
  undefined8 uStack_a8;
  longlong lStack_a0;
  int *piStack_98;
  longlong lStack_90;
  longlong lStack_88;
  undefined4 *puStack_80;
  undefined8 uStack_78;
  undefined auStack_70 [8];
  undefined8 uStack_68;
  undefined auStack_60 [16];
  undefined8 uStack_50;
  
  uStack_50 = 0xfffffffffffffffe;
  lVar10 = *(longlong *)(*(longlong *)(param_1 + 0x20) + 13000);
  if (lVar10 != 0) {
    lStack_88 = lVar10;
    func_0x0001405f8460(*(undefined8 *)(param_1 + 8),*(undefined *)(param_1 + 0x10));
    iVar16 = 0;
    iStackX_10 = 0;
    iVar11 = 0;
    iStackX_8 = 0;
    iVar15 = 0;
    lVar12 = 0;
    lStack_a0 = 0;
    lVar17 = 0;
    lStack_90 = 0x680;
    lVar14 = 0xa8;
    lStackX_20 = 0xa8;
    piStack_98 = (int *)(param_1 + 0x38);
    do {
      puVar7 = (undefined4 *)func_0x000140c02500(lVar10,*(undefined *)(param_1 + 0x10),iVar15);
      puStack_80 = puVar7;
      if (puVar7 == (undefined4 *)0x0) {
        uVar8 = func_0x00014116c8c0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lStack_90));
        func_0x0001411b1fb0(uVar8,0,600);
        func_0x0001411b1f90(uVar8,600);
      }
      else {
        iVar4 = func_0x000140b558b0();
        uStackX_18 = CONCAT44(uStackX_18._4_4_,iVar4 - puVar7[2]);
        if ((uint)(iVar4 - puVar7[2]) < 600) {
          iStackX_10 = iVar16 + 1;
          lStackX_20 = lVar14 + -1;
          lVar14 = lStackX_20;
          iVar16 = iStackX_10;
          if (iVar11 == 0) {
            lVar12 = lVar17;
            iVar11 = iVar15;
            iStackX_8 = iVar15;
            lStack_a0 = lVar17;
          }
        }
        else {
          if (iVar11 == 0) {
            *piStack_98 = iVar16;
          }
          else {
            if (lVar12 <= lVar17) {
              piVar13 = (int *)(param_1 + 0x38 + lVar12 * 4);
              for (lVar10 = (lVar17 - lVar12) + 1; puVar7 = puStack_80, lVar10 != 0;
                  lVar10 = lVar10 + -1) {
                *piVar13 = iVar16;
                piVar13 = piVar13 + 1;
              }
            }
            iStackX_8 = 0;
            lVar12 = 0;
            lStack_a0 = 0;
          }
          lVar10 = (lVar17 + lVar14) * 8 + 0x140;
          uVar8 = func_0x00014116c8c0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar10));
          plVar1 = *(longlong **)(puVar7 + 4);
          iVar16 = iStackX_10;
          iVar11 = iStackX_8;
          uStack_68 = uVar8;
          if ((plVar1 == (longlong *)0x0) || (*(int *)((longlong)plVar1 + 0x14) < 1)) {
            func_0x0001411b1fb0(uVar8,0,600);
            func_0x0001411b1f90(uVar8,600);
            lVar14 = lStackX_20;
          }
          else {
            uVar6 = *(undefined4 *)((longlong)plVar1 + 0x1c);
            lVar12 = (lStackX_20 + lVar17) * 8 + -0xa0;
            lVar14 = **(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
            uVar8 = (**(code **)(*plVar1 + 0x28))(plVar1);
            (**(code **)(lVar14 + 0x88))(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12),uVar8)
            ;
            lVar14 = lStackX_20;
            lVar12 = (lVar17 + lStackX_20) * 8;
            uVar3 = func_0x000140c01d40(lStack_88,*puStack_80);
            func_0x0001411563d0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12),uVar3);
            plVar2 = *(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
            (**(code **)(*plVar2 + 0x70))(plVar2,*(int *)(lStack_88 + 0x418) == 3);
            func_0x0001411574b0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12),plVar1,
                                0x141411390);
            lVar12 = (lVar17 + lVar14) * 8 + 0xa0;
            lVar14 = **(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
            uVar5 = func_0x00014086f610(*(undefined8 *)(param_1 + 0x18),uVar6);
            (**(code **)(lVar14 + 0x68))(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12),uVar5)
            ;
            puVar9 = (undefined8 *)
                     func_0x00014086f2c0(*(undefined8 *)(param_1 + 0x18),auStack_70,uVar6);
            plVar2 = *(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
            (**(code **)(*plVar2 + 0x88))(plVar2,*puVar9);
            func_0x000140f77530(auStack_70);
            if (*(char *)(param_1 + 0x10) == '\0') {
              func_0x0001411780f0(auStack_60);
              uVar8 = (**(code **)(*plVar1 + 0x70))(plVar1,0,0);
              uVar8 = func_0x0001411782e0(auStack_60,uVar8);
              func_0x000140f776d0(*(longlong *)(lVar10 + *(longlong *)(param_1 + 8)) + 0xf0,uVar8);
              func_0x000141178110(auStack_60);
            }
            else {
              uVar8 = func_0x000140d67170();
              func_0x00014097eee0(uVar8,&uStack_78,plVar1,1,1,0,0);
              func_0x000140f776d0(*(longlong *)(lVar10 + *(longlong *)(param_1 + 8)) + 0xf0,
                                  uStack_78);
              func_0x000140f77530(&uStack_78);
            }
            uStack_a8 = _DAT_141ae72a0;
            uVar8 = (**(code **)(*plVar1 + 0x20))(plVar1);
            func_0x000140f924a0(uVar8,&uStack_a8);
            func_0x000140f75f80(&uStack_a8);
            uVar6 = func_0x00014097ea30(*(undefined8 *)(param_1 + 0x18),2,&uStack_a8);
            uVar8 = func_0x00014097ea10(*(undefined8 *)(param_1 + 0x18),2);
            func_0x00014116f0b0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar10),uVar8,uVar6,0);
            func_0x0001411b1fb0(uStack_68,0,600);
            func_0x0001411b1f90(uStack_68,uStackX_18 & 0xffffffff);
            if (*(int *)((longlong)plVar1 + 0x14) < 2) {
              plVar1 = *(longlong **)(lVar10 + *(longlong *)(param_1 + 8));
              (**(code **)(*plVar1 + 0x88))(plVar1,0x14168be40);
            }
            else {
              uStackX_18 = _DAT_141ae73b8;
              func_0x000140f77fa0(&uStackX_18,0x1414081f0);
              plVar1 = *(longlong **)(lVar10 + *(longlong *)(param_1 + 8));
              (**(code **)(*plVar1 + 0x88))(plVar1,uStackX_18);
              func_0x000140f77530(&uStackX_18);
            }
            func_0x000140f74f30(&uStack_a8);
            lVar12 = lStack_a0;
            lVar14 = lStackX_20;
          }
        }
      }
      iVar15 = iVar15 + 1;
      lVar17 = lVar17 + 1;
      piStack_98 = piStack_98 + 1;
      lStack_90 = lStack_90 + 8;
      lVar10 = lStack_88;
    } while (iVar15 < 0x14);
  }
  return;
}



/* FUNCTION 1405fa260 FUN_1405fa260 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1405fa260(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  undefined uVar3;
  int iVar4;
  int iVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  longlong *plVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  int iVar13;
  int *piVar14;
  longlong lVar15;
  int iVar16;
  int iStackX_8;
  int iStackX_10;
  undefined8 uStackX_18;
  longlong lStackX_20;
  undefined8 uStack_98;
  longlong lStack_90;
  longlong lStack_88;
  int *piStack_80;
  undefined8 uStack_78;
  undefined auStack_70 [8];
  undefined8 uStack_68;
  undefined auStack_60 [16];
  undefined8 uStack_50;
  
  uStack_50 = 0xfffffffffffffffe;
  lVar12 = *(longlong *)(*(longlong *)(param_1 + 0x20) + 13000);
  lStack_90 = lVar12;
  func_0x0001405f8460(*(undefined8 *)(param_1 + 8),*(undefined *)(param_1 + 0x10));
  iStackX_10 = 0;
  iVar13 = 0;
  iStackX_8 = 0;
  iVar16 = 0;
  lVar11 = 0;
  lStack_88 = 0;
  lVar15 = 0;
  lStackX_20 = 0xa8;
  piStack_80 = (int *)(param_1 + 0x38);
  do {
    lVar1 = lStackX_20;
    iVar4 = func_0x000140c022d0(lVar12,*(undefined *)(param_1 + 0x10),iVar16);
    iVar5 = func_0x000140b558b0();
    uStackX_18 = CONCAT44(uStackX_18._4_4_,iVar5 - iVar4);
    if ((uint)(iVar5 - iVar4) < 600) {
      iStackX_10 = iStackX_10 + 1;
      lStackX_20 = lVar1 + -1;
      if (iVar13 == 0) {
        lVar11 = lVar15;
        iVar13 = iVar16;
        iStackX_8 = iVar16;
        lStack_88 = lVar15;
      }
    }
    else {
      if (iVar13 == 0) {
        *piStack_80 = iStackX_10;
      }
      else {
        if (lVar11 <= lVar15) {
          piVar14 = (int *)(param_1 + 0x38 + lVar11 * 4);
          for (lVar12 = (lVar15 - lVar11) + 1; lVar12 != 0; lVar12 = lVar12 + -1) {
            *piVar14 = iStackX_10;
            piVar14 = piVar14 + 1;
          }
        }
        iVar13 = 0;
        iStackX_8 = 0;
        lVar11 = 0;
        lStack_88 = 0;
      }
      plVar8 = (longlong *)func_0x000140c022a0(lStack_90,*(undefined *)(param_1 + 0x10),iVar16);
      lVar12 = (lVar15 + lVar1) * 8 + 0x140;
      uVar9 = func_0x00014116c8c0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12));
      uStack_68 = uVar9;
      if (plVar8 == (longlong *)0x0) {
        func_0x0001411b1fb0(uVar9,0,600);
        func_0x0001411b1f90(uVar9,600);
      }
      else {
        uVar7 = *(undefined4 *)((longlong)plVar8 + 0x1c);
        lVar11 = (lStackX_20 + lVar15) * 8 + -0xa0;
        lVar1 = **(longlong **)(lVar11 + *(longlong *)(param_1 + 8));
        uVar9 = (**(code **)(*plVar8 + 0x28))(plVar8);
        (**(code **)(lVar1 + 0x88))(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar11),uVar9);
        lVar1 = lStackX_20;
        lVar11 = (lVar15 + lStackX_20) * 8;
        uVar3 = func_0x000140c01d40(lStack_90,*(undefined4 *)(lStack_90 + 0x158));
        func_0x0001411563d0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar11),uVar3);
        plVar2 = *(longlong **)(lVar11 + *(longlong *)(param_1 + 8));
        (**(code **)(*plVar2 + 0x70))(plVar2,*(int *)(lStack_90 + 0x418) == 3);
        func_0x0001411574b0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar11),plVar8,0x141411390)
        ;
        lVar11 = (lVar15 + lVar1) * 8 + 0xa0;
        lVar1 = **(longlong **)(lVar11 + *(longlong *)(param_1 + 8));
        uVar6 = func_0x00014086f610(*(undefined8 *)(param_1 + 0x18),uVar7);
        (**(code **)(lVar1 + 0x68))(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar11),uVar6);
        puVar10 = (undefined8 *)
                  func_0x00014086f2c0(*(undefined8 *)(param_1 + 0x18),auStack_70,uVar7);
        plVar2 = *(longlong **)(lVar11 + *(longlong *)(param_1 + 8));
        (**(code **)(*plVar2 + 0x88))(plVar2,*puVar10);
        func_0x000140f77530(auStack_70);
        if (*(char *)(param_1 + 0x10) == '\0') {
          func_0x0001411780f0(auStack_60);
          lVar11 = (**(code **)(*plVar8 + 0x70))(plVar8,1);
          if (lVar11 == 0) {
            uVar9 = (**(code **)(*plVar8 + 0x28))(plVar8);
          }
          else {
            uVar9 = func_0x0001411782e0(auStack_60,lVar11);
          }
          func_0x000140f776d0(*(longlong *)(lVar12 + *(longlong *)(param_1 + 8)) + 0xf0,uVar9);
          func_0x000141178110(auStack_60);
        }
        else {
          uVar9 = func_0x000140d67170();
          func_0x00014097eee0(uVar9,&uStack_78,plVar8,1,1,0,0);
          func_0x000140f776d0(*(longlong *)(lVar12 + *(longlong *)(param_1 + 8)) + 0xf0,uStack_78);
          func_0x000140f77530(&uStack_78);
        }
        uStack_98 = _DAT_141ae72a0;
        uVar9 = (**(code **)(*plVar8 + 0x20))(plVar8);
        func_0x000140f924a0(uVar9,&uStack_98);
        func_0x000140f75f80(&uStack_98);
        uVar7 = func_0x00014097ea30(*(undefined8 *)(param_1 + 0x18),2,&uStack_98);
        uVar9 = func_0x00014097ea10(*(undefined8 *)(param_1 + 0x18),2);
        func_0x00014116f0b0(*(undefined8 *)(*(longlong *)(param_1 + 8) + lVar12),uVar9,uVar7,0);
        func_0x0001411b1fb0(uStack_68,0,600);
        func_0x0001411b1f90(uStack_68,uStackX_18 & 0xffffffff);
        if (*(int *)((longlong)plVar8 + 0x14) < 2) {
          plVar8 = *(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
          (**(code **)(*plVar8 + 0x88))(plVar8,0x14168be40);
        }
        else {
          uStackX_18 = _DAT_141ae73b8;
          func_0x000140f77fa0(&uStackX_18,0x1414081f0);
          plVar8 = *(longlong **)(lVar12 + *(longlong *)(param_1 + 8));
          (**(code **)(*plVar8 + 0x88))(plVar8,uStackX_18);
          func_0x000140f77530(&uStackX_18);
        }
        func_0x000140f74f30(&uStack_98);
        lVar11 = lStack_88;
        iVar13 = iStackX_8;
      }
    }
    iVar16 = iVar16 + 1;
    lVar15 = lVar15 + 1;
    piStack_80 = piStack_80 + 1;
    lVar12 = lStack_90;
  } while (iVar16 < 0x14);
  return;
}


