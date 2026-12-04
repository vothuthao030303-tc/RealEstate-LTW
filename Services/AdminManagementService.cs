using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
namespace RealEstate.Services;
public class AdminManagementService(ApplicationDbContext db)
{
 public async Task<string?> AccountAsync(int id,int actor,int roleId,bool active){
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var a=await db.Accounts.Include(x=>x.Role).FirstOrDefaultAsync(x=>x.Id==id);
  var role=await db.Roles.FindAsync(roleId);
  if(a==null || role==null || role.Name is not ("Admin" or "User"))return "Dữ liệu không hợp lệ.";
  if(id==actor)return "Không thể tự thay đổi quyền hoặc trạng thái.";
  if(a.Role.Name=="Admin" && a.IsActive && (!active || role.Name!="Admin") && await db.Accounts.CountAsync(x=>x.IsActive && x.Role.Name=="Admin")<=1)return "Phải giữ ít nhất một Admin hoạt động.";
  a.RoleId=roleId;a.IsActive=active;await db.SaveChangesAsync();await tx.CommitAsync();return null;
 }
 public async Task<string?> OrderAsync(int id,byte next,decimal deposit){
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var o=await db.Orders.Include(x=>x.OrderDetails).ThenInclude(x=>x.Property).FirstOrDefaultAsync(x=>x.Id==id);
  if(o==null || o.OrderDetails.Count==0)return "Không tìm thấy đơn hợp lệ.";
  if(!((o.Status==0 && next is 1 or 4)||(o.Status==1 && next is 2 or 4)||(o.Status==2 && next==3)))return "Không thể chuyển trạng thái.";
  if(next==4 && (o.DepositAmount!=0 || o.PaymentStatus!=0))return "Không thể hủy đơn đã thanh toán.";
  if(next==2 && (deposit<=0 || deposit>o.TotalAmount || decimal.Round(deposit,2)!=deposit))return "Tiền cọc không hợp lệ.";
  foreach(var d in o.OrderDetails){
   if(d.Property.Status!=2)return "Bất động sản không còn ở trạng thái giữ chỗ.";
   if(await db.OrderDetails.AnyAsync(x=>x.PropertyId==d.PropertyId && x.OrderId!=id && x.Order.Status!=4))return "Bất động sản thuộc đơn khác.";
   if(next==3 || next==4){d.Property.Status=(byte)(next==3?3:1);d.Property.IsFeatured=false;d.Property.UpdatedAt=DateTime.Now;}
  }
  if(next==2){o.DepositAmount=deposit;o.PaymentStatus=1;}
  if(next==3)o.PaymentStatus=2;
  o.Status=next;o.UpdatedAt=DateTime.Now;await db.SaveChangesAsync();await tx.CommitAsync();return null;
 }
 public async Task<string?> AmenityAsync(int id,string name,string? icon,bool active){
  name=name?.Trim()??"";if(name.Length==0||name.Length>100||icon?.Length>100)return "Dữ liệu không hợp lệ.";
  if(await db.Amenities.AnyAsync(x=>x.Id!=id && x.Name==name))return "Tên tiện ích đã tồn tại.";
  var a=id==0?new Amenity():await db.Amenities.FindAsync(id);if(a==null)return "Không tìm thấy tiện ích.";
  if (!RealEstate.Helpers.AmenityIconHelper.IsAllowed(icon)) return "Icon phải là URL HTTPS hoặc tên icon hợp lệ.";
  a.Name=name;a.Icon=icon?.Trim();a.IsActive=active;if(id==0)db.Add(a);await db.SaveChangesAsync();return null;
 }
 public async Task<string?> DeleteAmenityAsync(int id){
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var item=await db.Amenities.Include(x=>x.Properties).FirstOrDefaultAsync(x=>x.Id==id);
  if(item==null)return "Không tìm thấy tiện ích.";
  if(item.Properties.Any())return "Tiện ích đang được sử dụng. Hãy bỏ gán trước khi xóa.";
  db.Remove(item);await db.SaveChangesAsync();await tx.CommitAsync();return null;
 }
 public async Task<string?> AssignAsync(int id,int[] amenities){
  var p=await db.Properties.Include(x=>x.Amenities).FirstOrDefaultAsync(x=>x.Id==id);if(p==null)return "Không tìm thấy bất động sản.";
  var a=await db.Amenities.Where(x=>amenities.Contains(x.Id)).ToListAsync();
  if(a.Count!=amenities.Distinct().Count())return "Lựa chọn không hợp lệ.";
  p.Amenities.Clear();foreach(var x in a)p.Amenities.Add(x);await db.SaveChangesAsync();return null;
 }
}
