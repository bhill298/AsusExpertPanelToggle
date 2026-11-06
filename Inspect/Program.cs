using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Collections.Generic;
class Program {
static MetadataReader md;
static string Token(int t) { try { var h=MetadataTokens.Handle(t); return h.Kind switch {
HandleKind.MethodDefinition => md.GetString(md.GetMethodDefinition((MethodDefinitionHandle)h).Name),
HandleKind.MemberReference => md.GetString(md.GetMemberReference((MemberReferenceHandle)h).Name),
HandleKind.FieldDefinition => md.GetString(md.GetFieldDefinition((FieldDefinitionHandle)h).Name),
HandleKind.TypeDefinition => md.GetString(md.GetTypeDefinition((TypeDefinitionHandle)h).Name),
HandleKind.TypeReference => md.GetString(md.GetTypeReference((TypeReferenceHandle)h).Name),
HandleKind.UserString => "\""+md.GetUserString((UserStringHandle)h)+"\"", _ => h.Kind+":"+t.ToString("X") }; } catch {return t.ToString("X");} }
static void Main(string[] args) {
using var pe=new PEReader(File.OpenRead(Environment.GetEnvironmentVariable("INSPECT_ASSEMBLY") ?? @"C:\Program Files\ASUS ExpertPanel\panel.dll")); md=pe.GetMetadataReader();
var ops=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)).ToDictionary(o=>(ushort)o.Value);
foreach(var th in md.TypeDefinitions) {var td=md.GetTypeDefinition(th); var tn=md.GetString(td.Name);
foreach(var mh in td.GetMethods()) {var m=md.GetMethodDefinition(mh);var name=md.GetString(m.Name); if(!args.Any(a=>(tn+"."+name).Contains(a,StringComparison.OrdinalIgnoreCase)) || m.RelativeVirtualAddress==0) continue;
Console.WriteLine("\n"+tn+"."+name); var il=pe.GetMethodBody(m.RelativeVirtualAddress).GetILBytes();
for(int i=0;i<il.Length;) {int pos=i;ushort c=il[i++];if(c==254)c=(ushort)(65024|il[i++]);var op=ops[c];string val="";switch(op.OperandType){
case OperandType.InlineNone:break;
case OperandType.ShortInlineBrTarget: val=(i+1+(sbyte)il[i]).ToString("X4");i++;break;
case OperandType.ShortInlineI:case OperandType.ShortInlineVar:val=il[i++].ToString();break;
case OperandType.InlineVar:val=BitConverter.ToUInt16(il,i).ToString();i+=2;break;
case OperandType.InlineBrTarget:val=(i+4+BitConverter.ToInt32(il,i)).ToString("X4");i+=4;break;
case OperandType.InlineI:val=BitConverter.ToInt32(il,i).ToString();i+=4;break;
case OperandType.ShortInlineR:val=BitConverter.ToSingle(il,i).ToString();i+=4;break;
case OperandType.InlineI8:case OperandType.InlineR:val=BitConverter.ToInt64(il,i).ToString();i+=8;break;
case OperandType.InlineSwitch:int n=BitConverter.ToInt32(il,i);i+=4+4*n;val="switch";break;
default:val=Token(BitConverter.ToInt32(il,i));i+=4;break;
}Console.WriteLine($"{pos:X4}: {op.Name} {val}"); }
}}}}
