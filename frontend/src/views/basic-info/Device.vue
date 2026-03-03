<template>
  <div class="device-container">
    <h2>内镜设备管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="设备名称">
          <el-input v-model="searchForm.name" placeholder="请输入设备名称"></el-input>
        </el-form-item>
        <el-form-item label="设备型号">
          <el-input v-model="searchForm.model" placeholder="请输入设备型号"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="success" @click="exportToExcel">导出</el-button>
          <el-button type="primary" @click="handleAdd">新增设备</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="deviceList" style="width: 100%" @row-dblclick="handleEdit">
        <el-table-column prop="Id" label="设备ID" width="100"></el-table-column>
        <el-table-column prop="Name" label="设备名称"></el-table-column>
        <el-table-column prop="Model" label="设备型号" width="150"></el-table-column>
        <el-table-column prop="Manufacturer" label="制造商" width="150"></el-table-column>
        <el-table-column prop="Department" label="所属科室" width="150"></el-table-column>
        <el-table-column prop="Location" label="存放位置" width="150"></el-table-column>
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
    
    <!-- 新增/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogType === 'add' ? '新增设备' : '编辑设备'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="设备编码" prop="Code">
          <el-input v-model="form.Code" placeholder="请输入设备编码"></el-input>
        </el-form-item>
        <el-form-item label="设备名称" prop="Name">
          <el-input v-model="form.Name" placeholder="请输入设备名称"></el-input>
        </el-form-item>
        <el-form-item label="设备型号" prop="Model">
          <el-input v-model="form.Model" placeholder="请输入设备型号"></el-input>
        </el-form-item>
        <el-form-item label="制造商" prop="Manufacturer">
          <el-input v-model="form.Manufacturer" placeholder="请输入制造商"></el-input>
        </el-form-item>
        <el-form-item label="所属科室" prop="Department">
          <el-select v-model="form.Department" placeholder="请选择所属科室">
            <el-option label="消化内科" value="消化内科"></el-option>
            <el-option label="耳鼻喉科" value="耳鼻喉科"></el-option>
            <el-option label="宫腔镜科" value="宫腔镜科"></el-option>
            <el-option label="门诊手术室" value="门诊手术室"></el-option>
            <el-option label="住院手术室" value="住院手术室"></el-option>
            <el-option label="其他" value="其他"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="存放位置" prop="Location">
          <el-input v-model="form.Location" placeholder="请输入存放位置"></el-input>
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
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import * as XLSX from 'xlsx'
import request from '../../utils/request'

const searchForm = reactive({
  name: '',
  model: ''
})

const deviceList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 对话框状态
const dialogVisible = ref(false)
const dialogType = ref('add')

// 表单数据
const form = reactive({
  Id: '',
  Code: '',
  Name: '',
  Model: '',
  Manufacturer: '',
  Department: '',
  Location: '',
  IsActive: true,
  ConsumableRelations: []
})

// 表单验证规则
const rules = {
  Code: [
    { required: true, message: '请输入设备编码', trigger: 'blur' }
  ],
  Name: [
    { required: true, message: '请输入设备名称', trigger: 'blur' }
  ],
  Model: [
    { required: true, message: '请输入设备型号', trigger: 'blur' }
  ],
  Manufacturer: [
    { required: true, message: '请输入制造商', trigger: 'blur' }
  ],
  Department: [
    { required: true, message: '请输入所属科室', trigger: 'blur' }
  ],
  Location: [
    { required: true, message: '请输入存放位置', trigger: 'blur' }
  ]
}

const formRef = ref(null)

// 获取设备列表
const getDeviceList = async () => {
  try {
    const response = await request.get('/api/basic-info/devices', {
      params: {
        keyword: searchForm.name
      }
    })
    // 过滤掉已删除的记录
    deviceList.value = (response || []).filter(item => item.Deleted !== 1)
    total.value = deviceList.value.length
  } catch (error) {
    console.error('获取设备列表失败:', error)
    ElMessage.error('获取设备列表失败')
  }
}

const handleSearch = () => {
  console.log('搜索条件:', searchForm)
  getDeviceList()
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.model = ''
  getDeviceList()
}

const handleSizeChange = (size) => {
  pageSize.value = size
  getDeviceList()
}

const handleCurrentChange = (current) => {
  currentPage.value = current
  getDeviceList()
}

const handleStatusChange = async (row) => {
  // 处理状态变更
  console.log('状态变更:', row)
  try {
    // 发送更新请求
    const updateData = {
      ...row,
      IsActive: Boolean(row.IsActive)
    }
    await request.put(`/api/basic-info/devices/${row.Id}`, updateData)
    ElMessage.success('状态更新成功')
  } catch (error) {
    console.error('状态更新失败:', error)
    ElMessage.error('状态更新失败')
    // 恢复原状态
    getDeviceList()
  }
}

const handleAdd = () => {
  dialogType.value = 'add'
  // 重置表单
  Object.assign(form, {
    Id: '',
    Code: '',
    Name: '',
    Model: '',
    Manufacturer: '',
    Department: '',
    Location: '',
    IsActive: true,
    ConsumableRelations: []
  })
  dialogVisible.value = true
}

const handleEdit = (row) => {
  dialogType.value = 'edit'
  // 填充表单，确保ConsumableRelations字段存在
  Object.assign(form, {
    ...row,
    ConsumableRelations: row.ConsumableRelations || []
  })
  dialogVisible.value = true
}

const handleDelete = (id) => {
  console.log('删除设备，ID:', id)
  ElMessageBox.confirm('确定要删除此设备吗？', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        console.log('用户确认删除设备，ID:', id)
        try {
          // 查找要删除的设备
          const device = deviceList.value.find(d => d.Id === id)
          if (device) {
            // 设置Deleted为1
            const updateData = {
              ...device,
              Deleted: 1
            }
            await request.put(`/api/basic-info/devices/${id}`, updateData)
            ElMessage.success('删除成功')
            getDeviceList()
          }
        } catch (error) {
          console.error('删除设备失败:', error)
          ElMessage.error('删除设备失败')
        }
      }).catch(() => {
        console.log('用户取消删除设备')
      })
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
          await request.post('/api/basic-info/devices', addForm)
          ElMessage.success('新增成功')
        } else {
          // 确保 IsActive 是布尔值
          form.IsActive = Boolean(form.IsActive)
          await request.put(`/api/basic-info/devices/${form.Id}`, form)
          ElMessage.success('编辑成功')
        }
        dialogVisible.value = false
        getDeviceList()
      } catch (error) {
        console.error('提交失败:', error)
        ElMessage.error(error.message || (dialogType.value === 'add' ? '新增失败' : '编辑失败'))
      }
    }
  })
}

// 导出Excel
const exportToExcel = () => {
  if (deviceList.value.length === 0) {
    ElMessage.warning('没有数据可导出')
    return
  }
  
  // 准备导出数据
  const exportData = deviceList.value.map(item => ({
    '设备ID': item.Id,
    '设备编码': item.Code,
    '设备名称': item.Name,
    '设备型号': item.Model,
    '制造商': item.Manufacturer,
    '所属科室': item.Department,
    '存放位置': item.Location,
    '状态': item.IsActive ? '启用' : '禁用'
  }))
  
  // 创建工作簿和工作表
  const ws = XLSX.utils.json_to_sheet(exportData)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '设备信息')
  
  // 导出文件
  const fileName = `设备信息_${new Date().toISOString().split('T')[0]}.xlsx`
  XLSX.writeFile(wb, fileName)
  
  ElMessage.success('导出成功')
}

// 初始化
onMounted(() => {
  getDeviceList()
})
</script>

<style scoped>
.device-container {
  padding: 20px;
}
</style>