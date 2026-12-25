// Read-only disassembly of observed leaf virtual methods; does not create functions.
//@category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.app.util.PseudoDisassembler;
import ghidra.app.util.PseudoInstruction;
import ghidra.program.model.address.Address;
import java.io.*;

public class DumpPagingAssembly extends GhidraScript {
    public void run() throws Exception {
        File out=new File(getScriptArgs()[0]);
        if(out.exists()) throw new IOException("Output exists");
        PseudoDisassembler decoder=new PseudoDisassembler(currentProgram);
        try(PrintWriter w=new PrintWriter(out,"UTF-8")) {
            w.println("sha256\t"+currentProgram.getExecutableSHA256());
            for(String value:new String[]{"1405f99f0","1405f99e0"}) {
                Address a=toAddr(value);
                for(int i=0;i<40;i++) {
                    PseudoInstruction ins=decoder.disassemble(a);
                    w.println(a+"\t"+ins);
                    String m=ins.getMnemonicString();
                    if(m.equalsIgnoreCase("RET") || m.equalsIgnoreCase("JMP")) break;
                    a=a.add(ins.getLength());
                }
            }
        }
    }
}
