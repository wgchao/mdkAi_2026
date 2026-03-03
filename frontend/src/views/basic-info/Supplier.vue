<template>
  <div class="supplier-container">
    <h2>供应商管理</h2>
    
    <!-- Tab页 -->
    <el-tabs v-model="activeTab" class="mt-4">
      <!-- 首页Tab -->
      <el-tab-pane label="详细信息" name="home">
        <el-card>
          <el-form :inline="true" :model="searchForm" class="mb-4">
            <el-form-item label="供应商名称">
              <el-input v-model="searchForm.name" placeholder="请输入供应商名称"></el-input>
            </el-form-item>
            <el-form-item label="联系人">
              <el-input v-model="searchForm.contact" placeholder="请输入联系人"></el-input>
            </el-form-item>
            <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="success" @click="exportToExcel">导出</el-button>
          <el-button type="primary" @click="handleAdd">新增供应商</el-button>
        </el-form-item>
          </el-form>
          <el-table :data="supplierList" style="width: 100%" @row-dblclick="handleEdit">
            <el-table-column prop="Id" label="供应商ID" width="100"></el-table-column>
            <el-table-column prop="Name" label="供应商名称"></el-table-column>
            <el-table-column prop="ContactPerson" label="联系人" width="120"></el-table-column>
            <el-table-column prop="ContactPhone" label="联系电话" width="150"></el-table-column>
            <el-table-column prop="Address" label="地址"></el-table-column>
            <el-table-column prop="IsActive" label="状态" width="100">
              <template #default="scope">
                <el-switch
                  v-model="scope.row.IsActive"
                  :active-value="true"
                  :inactive-value="false"
                  @change="handleStatusChange(scope.row)"
                ></el-switch>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="150" fixed="right">
              <template #default="scope">
                <el-button size="small" type="primary" @click="handleEdit(scope.row)">编辑</el-button>
                <el-button size="small" type="danger" @click="handleDelete(scope.row.Id)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            v-model:current-page="currentPage"
            v-model:page-size="pageSize"
            :page-sizes="[10, 20, 50, 100]"
            layout="total, sizes, prev, pager, next, jumper"
            :total="total"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            class="mt-4"
          ></el-pagination>
        </el-card>
      </el-tab-pane>
      
      <!-- 评分Tab -->
      <el-tab-pane label="评分" name="rating">
        <el-card>
          <el-row :gutter="20">
            <!-- 左侧：选择供应商 -->
            <el-col :span="5">
              <div class="supplier-select-section">
                <h3>选择供应商</h3>
                <el-select v-model="selectedSupplierId" placeholder="请选择供应商" style="width: 100%">
                  <el-option
                    v-for="supplier in supplierList"
                    :key="supplier.Id"
                    :label="supplier.Name"
                    :value="supplier.Id"
                  ></el-option>
                </el-select>
                <div v-if="selectedSupplier" class="supplier-info mt-5">
                  <h4>供应商信息</h4>
                  <el-descriptions :column="1" border label-width="120px">
                    <el-descriptions-item label="供应商名称">{{ selectedSupplier.Name }}</el-descriptions-item>
                    <el-descriptions-item label="联系人">{{ selectedSupplier.ContactPerson }}</el-descriptions-item>
                    <el-descriptions-item label="联系电话">{{ selectedSupplier.ContactPhone }}</el-descriptions-item>
                    <el-descriptions-item label="地址">{{ selectedSupplier.Address }}</el-descriptions-item>
                  </el-descriptions>
                </div>
              </div>
            </el-col>
            
            <!-- 中间：评分表单 -->
            <el-col :span="6">
              <div class="rating-form-section">
                <h3>评分表单</h3>
                <el-table :data="ratingItems" style="width: 100%">
                  <el-table-column label="评分项目" width="100">
                    <template #default="{row}">
                      {{ row.label }}
                    </template>
                  </el-table-column>
                  <el-table-column label="评分">
                    <template #default="{row}">
                      <el-rate v-model="ratingForm[`${row.key}`]" :max="5" show-text :texts="['很差', '较差', '一般', '良好', '优秀']"></el-rate>
                    </template>
                  </el-table-column>
                </el-table>
                <div class="mt-4">
                  <h4>文字评价</h4>
                  <el-input v-model="ratingForm.comment" type="textarea" rows="4" placeholder="请输入评价内容"></el-input>
                </div>
              </div>
            </el-col>
            
            <!-- 右侧：历史评价记录 -->
            <el-col :span="13">
              <div class="history-rating-section">
                <h3>历史评价</h3>
                <div v-if="selectedSupplier" class="overall-rating mb-4">
                  <h4>综合评分</h4>
                  <div class="rating-value">{{ overallRating.toFixed(1) }}</div>
                  <el-rate v-model="overallRating" :max="5" disabled show-score></el-rate>
                </div>
                <el-table :data="supplierRatings" style="width: 100%">
                  <el-table-column prop="RatingDate" label="评价日期" width="100">
                    <template #default="scope">
                      {{ scope.row.RatingDate.split('T')[0] }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="ProductQuality" label="产品质量" width="130">
                    <template #default="scope">
                      <el-rate v-model="scope.row.ProductQuality" :max="5" disabled></el-rate>
                    </template>
                  </el-table-column>
                  <el-table-column prop="ServiceAttitude" label="服务态度" width="130">
                    <template #default="scope">
                      <el-rate v-model="scope.row.ServiceAttitude" :max="5" disabled></el-rate>
                    </template>
                  </el-table-column>
                  <el-table-column prop="DeliveryTimeliness" label="交付及时性" width="130">
                    <template #default="scope">
                      <el-rate v-model="scope.row.DeliveryTimeliness" :max="5" disabled></el-rate>
                    </template>
                  </el-table-column>
                  <el-table-column prop="PriceReasonableness" label="价格合理性" width="130">
                    <template #default="scope">
                      <el-rate v-model="scope.row.PriceReasonableness" :max="5" disabled></el-rate>
                    </template>
                  </el-table-column>
                  <el-table-column prop="Comment" label="评价内容"></el-table-column>
                </el-table>
              </div>
            </el-col>
          </el-row>
          
          <!-- 底部：操作按钮 -->
          <div class="rating-actions mt-4">
            <el-button type="primary" @click="submitRating">提交评分</el-button>
            <el-button type="success" @click="exportRatingReport">导出评价报表</el-button>
          </div>
        </el-card>
      </el-tab-pane>
    </el-tabs>
    
    <!-- 新增/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogType === 'add' ? '新增供应商' : '编辑供应商'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="供应商编码" prop="Code">
          <el-input v-model="form.Code" placeholder="请输入供应商编码"></el-input>
        </el-form-item>
        <el-form-item label="供应商名称" prop="Name">
          <el-input v-model="form.Name" placeholder="请输入供应商名称"></el-input>
        </el-form-item>
        <el-form-item label="联系人" prop="ContactPerson">
          <el-input v-model="form.ContactPerson" placeholder="请输入联系人"></el-input>
        </el-form-item>
        <el-form-item label="联系电话" prop="ContactPhone">
          <el-input v-model="form.ContactPhone" placeholder="请输入联系电话"></el-input>
        </el-form-item>
        <el-form-item label="邮箱" prop="Email">
          <el-input v-model="form.Email" placeholder="请输入邮箱"></el-input>
        </el-form-item>
        <el-form-item label="地址" prop="Address">
          <el-input v-model="form.Address" type="textarea" placeholder="请输入地址"></el-input>
        </el-form-item>
        <el-form-item label="状态" prop="IsActive">
          <el-switch
            v-model="form.IsActive"
          ></el-switch>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import * as XLSX from 'xlsx'
import request from '../../utils/request'

const searchForm = reactive({
  name: '',
  contact: ''
})

const supplierList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 对话框状态
const dialogVisible = ref(false)
const dialogType = ref('add')

// Tab页状态
const activeTab = ref('home')

// 评分相关变量
const selectedSupplierId = ref(null)
const selectedSupplier = computed(() => {
  return supplierList.value.find(s => s.Id === selectedSupplierId.value)
})

// 评分项目
const ratingItems = ref([
  { key: 'productQuality', label: '产品质量' },
  { key: 'serviceAttitude', label: '服务态度' },
  { key: 'deliveryTimeliness', label: '交付及时性' },
  { key: 'priceReasonableness', label: '价格合理性' }
])

// 评分表单
const ratingForm = reactive({
  productQuality: 0,
  serviceAttitude: 0,
  deliveryTimeliness: 0,
  priceReasonableness: 0,
  comment: ''
})

// 重置单个评分项
const resetItemScore = (key) => {
  ratingForm[key] = 0
}

// 评分验证规则
const ratingRules = {
  productQuality: [
    { required: true, message: '请评分产品质量', trigger: 'change' }
  ],
  serviceAttitude: [
    { required: true, message: '请评分服务态度', trigger: 'change' }
  ],
  deliveryTimeliness: [
    { required: true, message: '请评分交付及时性', trigger: 'change' }
  ],
  priceReasonableness: [
    { required: true, message: '请评分价格合理性', trigger: 'change' }
  ]
}

const ratingFormRef = ref(null)

// 供应商评分记录
const supplierRatings = ref([])

// 综合评分
const overallRating = ref(0)

// 获取供应商评分
const getSupplierRatings = async () => {
  if (!selectedSupplierId.value) {
    supplierRatings.value = []
    overallRating.value = 0
    return
  }
  
  try {
    const supplierId = selectedSupplierId.value
    const response = await request.get(`/api/basic-info/suppliers/${supplierId}/ratings`)
    supplierRatings.value = response || []
    
    // 获取综合评分
    const avgResponse = await request.get(`/api/basic-info/suppliers/${supplierId}/average-rating`)
    overallRating.value = avgResponse || 0
  } catch (error) {
    console.error('获取供应商评分失败:', error)
    ElMessage.error('获取供应商评分失败')
  }
}

// 监听供应商选择变化
watch(selectedSupplierId, () => {
  // 重置评分表单
  Object.assign(ratingForm, {
    productQuality: 0,
    serviceAttitude: 0,
    deliveryTimeliness: 0,
    priceReasonableness: 0,
    comment: ''
  })
  getSupplierRatings()
})

// 表单数据
const form = reactive({
  Id: '',
  Code: '',
  Name: '',
  ContactPerson: '',
  ContactPhone: '',
  Email: '',
  Address: '',
  IsActive: true
})

// 表单验证规则
const rules = {
  Code: [
    { required: true, message: '请输入供应商编码', trigger: 'blur' }
  ],
  Name: [
    { required: true, message: '请输入供应商名称', trigger: 'blur' }
  ],
  ContactPerson: [
    { required: true, message: '请输入联系人', trigger: 'blur' }
  ],
  ContactPhone: [
    { required: true, message: '请输入联系电话', trigger: 'blur' }
  ],
  Email: [
    { required: true, message: '请输入邮箱', trigger: 'blur' }
  ],
  Address: [
    { required: true, message: '请输入地址', trigger: 'blur' }
  ]
}

const formRef = ref(null)

// 获取供应商列表
const getSupplierList = async () => {
  try {
    // 合并名称和联系人作为搜索关键词
    const keyword = searchForm.name || searchForm.contact
    const response = await request.get('/api/basic-info/suppliers', {
      params: {
        keyword: keyword
      }
    })
    // 过滤掉已删除的记录
    supplierList.value = (response || []).filter(item => item.Deleted !== 1)
    total.value = supplierList.value.length
  } catch (error) {
    console.error('获取供应商列表失败:', error)
    ElMessage.error('获取供应商列表失败')
  }
}

const handleSearch = () => {
  console.log('搜索条件:', searchForm)
  getSupplierList()
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.contact = ''
  getSupplierList()
}

const handleSizeChange = (size) => {
  pageSize.value = size
  getSupplierList()
}

const handleCurrentChange = (current) => {
  currentPage.value = current
  getSupplierList()
}

const handleStatusChange = async (row) => {
  // 处理状态变更
  console.log('状态变更:', row)
  console.log('IsActive类型:', typeof row.IsActive)
  try {
    // 发送完整的供应商对象
    const updateData = {
      ...row,
      IsActive: Boolean(row.IsActive)
    }
    console.log('发送的数据:', updateData)
    console.log('IsActive类型(发送前):', typeof updateData.IsActive)
    const response = await request.put(`/api/basic-info/suppliers/${row.Id}`, updateData)
    console.log('API响应:', response)
    ElMessage.success('状态更新成功')
  } catch (error) {
    console.error('状态更新失败:', error)
    console.error('错误详情:', error.response)
    ElMessage.error('状态更新失败')
    // 恢复原状态
    getSupplierList()
  }
}

const handleAdd = () => {
  dialogType.value = 'add'
  // 重置表单
  Object.assign(form, {
    Id: '',
    Code: '',
    Name: '',
    ContactPerson: '',
    ContactPhone: '',
    Email: '',
    Address: '',
    IsActive: true
  })
  dialogVisible.value = true
}

const handleEdit = (row) => {
  dialogType.value = 'edit'
  // 填充表单
  Object.assign(form, row)
  dialogVisible.value = true
}

const handleSubmit = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        if (dialogType.value === 'add') {
          // 对于新增操作，移除 Id 字段
          const { Id, ...addForm } = form
          // 确保 IsActive 是布尔值
          addForm.IsActive = Boolean(addForm.IsActive)
          await request.post('/api/basic-info/suppliers', addForm)
          ElMessage.success('新增成功')
        } else {
          // 确保 IsActive 是布尔值
          form.IsActive = Boolean(form.IsActive)
          await request.put(`/api/basic-info/suppliers/${form.Id}`, form)
          ElMessage.success('编辑成功')
        }
        dialogVisible.value = false
        getSupplierList()
      } catch (error) {
        console.error('提交失败:', error)
        ElMessage.error(error.message || (dialogType.value === 'add' ? '新增失败' : '编辑失败'))
      }
    }
  })
}

const handleDelete = (id) => {
  console.log('删除供应商，ID:', id)
  ElMessageBox.confirm('确定要删除此供应商吗？', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        console.log('用户确认删除供应商，ID:', id)
        try {
          // 查找要删除的供应商
          const supplier = supplierList.value.find(s => s.Id === id)
          if (supplier) {
            // 设置Deleted为1
            const updateData = {
              ...supplier,
              Deleted: 1
            }
            await request.put(`/api/basic-info/suppliers/${id}`, updateData)
            ElMessage.success('删除成功')
            getSupplierList()
          }
        } catch (error) {
          console.error('删除供应商失败:', error)
          ElMessage.error('删除供应商失败')
        }
      }).catch(() => {
        console.log('用户取消删除供应商')
      })
}

// 导出Excel
const exportToExcel = () => {
  if (supplierList.value.length === 0) {
    ElMessage.warning('没有数据可导出')
    return
  }
  
  // 准备导出数据
  const exportData = supplierList.value.map(item => ({
    '供应商ID': item.Id,
    '供应商编码': item.Code,
    '供应商名称': item.Name,
    '联系人': item.ContactPerson,
    '联系电话': item.ContactPhone,
    '邮箱': item.Email,
    '地址': item.Address,
    '状态': item.IsActive ? '启用' : '禁用'
  }))
  
  // 创建工作簿和工作表
  const ws = XLSX.utils.json_to_sheet(exportData)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '供应商信息')
  
  // 导出文件
  const fileName = `供应商信息_${new Date().toISOString().split('T')[0]}.xlsx`
  XLSX.writeFile(wb, fileName)
  
  ElMessage.success('导出成功')
}

// 提交评分
const submitRating = async () => {
  if (!selectedSupplierId.value) {
    ElMessage.warning('请选择供应商')
    return
  }
  
  try {
    // 提交评分到后端
    const ratingData = {
      SupplierId: selectedSupplierId.value,
      ProductQuality: ratingForm.productQuality,
      ServiceAttitude: ratingForm.serviceAttitude,
      DeliveryTimeliness: ratingForm.deliveryTimeliness,
      PriceReasonableness: ratingForm.priceReasonableness,
      Comment: ratingForm.comment
    }
    
    await request.post('/api/basic-info/suppliers/ratings', ratingData)
    
    // 重置评分表单
    Object.assign(ratingForm, {
      productQuality: 0,
      serviceAttitude: 0,
      deliveryTimeliness: 0,
      priceReasonableness: 0,
      comment: ''
    })
    
    // 重新获取评分数据
    await getSupplierRatings()
    
    ElMessage.success('评分提交成功')
  } catch (error) {
    console.error('提交评分失败:', error)
    ElMessage.error('提交评分失败')
  }
}

// 导出评价报表
const exportRatingReport = async () => {
  try {
    // 从后端获取所有供应商的评分数据
    const response = await request.get('/api/basic-info/suppliers/ratings')
    const allRatings = response || []
    
    if (allRatings.length === 0) {
      ElMessage.warning('没有评价数据可导出')
      return
    }
    
    // 准备导出数据
    const exportData = allRatings.map(rating => {
      const supplier = supplierList.value.find(s => s.Id === rating.SupplierId)
      return {
        '评价ID': rating.Id,
        '供应商名称': supplier ? supplier.Name : '',
        '评价日期': rating.RatingDate.split('T')[0],
        '产品质量': rating.ProductQuality,
        '服务态度': rating.ServiceAttitude,
        '交付及时性': rating.DeliveryTimeliness,
        '价格合理性': rating.PriceReasonableness,
        '综合评分': ((rating.ProductQuality + rating.ServiceAttitude + rating.DeliveryTimeliness + rating.PriceReasonableness) / 4).toFixed(1),
        '评价内容': rating.Comment || ''
      }
    })
    
    // 创建工作簿和工作表
    const ws = XLSX.utils.json_to_sheet(exportData)
    const wb = XLSX.utils.book_new()
    XLSX.utils.book_append_sheet(wb, ws, '供应商评价')
    
    // 导出文件
    const fileName = `供应商评价报表_${new Date().toISOString().split('T')[0]}.xlsx`
    XLSX.writeFile(wb, fileName)
    
    ElMessage.success('导出成功')
  } catch (error) {
    console.error('导出评价报表失败:', error)
    ElMessage.error('导出评价报表失败')
  }
}

// 初始化
onMounted(() => {
  getSupplierList()
})
</script>

<style scoped>
.supplier-container {
  padding: 20px;
}

/* 评分相关样式 */
.supplier-select-section h3,
.rating-form-section h3,
.history-rating-section h3 {
  margin-bottom: 20px;
  color: #333;
  font-size: 16px;
  font-weight: bold;
}

.supplier-info h4 {
  margin-top: 20px;
  margin-bottom: 15px;
  color: #666;
  font-size: 14px;
}

.overall-rating {
  background-color: #f5f7fa;
  padding: 20px;
  border-radius: 8px;
  text-align: center;
}

.overall-rating h4 {
  margin-bottom: 10px;
  color: #666;
  font-size: 14px;
}

.rating-value {
  font-size: 32px;
  font-weight: bold;
  color: #409eff;
  margin-bottom: 10px;
}

/* 评分提示文字样式 */
:deep(.el-rate__text) {
  margin-left: 8px;
  text-align: right;
  color: #999;
}

.rating-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
}

/* 响应式调整 */
@media (max-width: 1200px) {
  .el-row {
    flex-direction: column;
  }
  
  .el-col {
    width: 100% !important;
    margin-bottom: 20px;
  }
}
</style>