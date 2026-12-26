// Read-only disassembly of requested addresses; does not create functions.
//@category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.app.util.PseudoDisassembler;
import ghidra.app.util.PseudoInstruction;
import ghidra.program.model.address.Address;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.util.*;

public class DumpClientAddresses extends GhidraScript {
    public void run() throws Exception {
        File out = new File(getScriptArgs()[0]);
        File targets = new File(getScriptArgs()[1]);
        if (out.exists()) throw new IOException("Output exists");
        PseudoDisassembler decoder = new PseudoDisassembler(currentProgram);
        List<String> lines = Files.readAllLines(targets.toPath(), StandardCharsets.UTF_8);
        try (PrintWriter w = new PrintWriter(out, "UTF-8")) {
            w.println("sha256\t" + currentProgram.getExecutableSHA256());
            w.println("image_base\t" + currentProgram.getImageBase());
            for (String raw : lines) {
                String value = raw.trim();
                if (value.isEmpty() || value.startsWith("#")) continue;
                if (value.startsWith("0x") || value.startsWith("0X")) value = value.substring(2);
                Address a = toAddr(value);
                w.println();
                w.println("TARGET\t" + a);
                for (int i = 0; i < 24; i++) {
                    PseudoInstruction ins = decoder.disassemble(a);
                    w.println(a + "\t" + ins);
                    String m = ins.getMnemonicString();
                    if (m.equalsIgnoreCase("RET") || m.equalsIgnoreCase("JMP")) break;
                    a = a.add(ins.getLength());
                }
            }
        }
    }
}
