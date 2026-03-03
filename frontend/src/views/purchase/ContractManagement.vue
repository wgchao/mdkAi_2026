<template>
  <div class="contract-management-container">
    <h2>合同管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="合同编号">
          <el-input v-model="searchForm.code" placeholder="请输入合同编号"></el-input>
        </el-form-item>
        <el-form-item label="供应商">
          <el-input v-model="searchForm.supplier" placeholder="请输入供应商名称"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增合同</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="contractList" style="width: 100%">
        <el-table-column prop="Id" label="合同ID" width="100"></el-table-column>
        <el-table-column prop="Code" label="合同编号" width="150"></el-table-column>
        <el-table-column prop="SupplierName" label="供应商" width="180"></el-table-column>
        <el-table-column prop="ContractDate" label="合同日期" width="150"></el-table-column>
        <el-table-column prop="Amount" label="合同金额" width="120"></el-table-column>
        <el-table-column prop="Status" label="状态" width="100"></el-table-column>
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
      :title="dialogType === 'add' ? '新增合同' : '编辑合同'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="合同编号" prop="Code">
          <el-input v-model="form.Code" placeholder="请输入合同编号"></el-input>
        </el-form-item>
        <el-form-item label="供应商" prop="SupplierId">
          <el-select v-model="form.SupplierId" placeholder="请选择供应商" style="width: 100%;">
            <el-option label="供应商1" value="1"></el-option>
            <el-option label="供应商2" value="2"></el-option>
            <el-option label="供应商3" value="3"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="合同日期" prop="ContractDate">
          <el-date-picker v-model="form.ContractDate" type="date" placeholder="请选择合同日期"></el-date-picker>
        </el-form-item>
        <el-form-item label="合同金额" prop="Amount">
          <el-input v-model.number="form.Amount" type="number" placeholder="请输入合同金额"></el-input>
        </el-form-item>
        <el-form-item label="状态" prop="Status">
          <el-select v-model="form.Status" placeholder="请选择状态" style="width: 100%;">
            <el-option label="未生效" value="0"></el-option>
            <el-option label="已生效" value="1"></el-option>
            <el-option label="已过期" value="2"></el-option>
          </el-select>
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
import request from '../../utils/request'

const searchForm = reactive({
  code: '',
  supplier: ''
})

const contractList = ref([])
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
  SupplierId: '',
  SupplierName: '',
  ContractDate: '',
  Amount: 0,
  Status: '0'
})

// 表单验证规则
const rules = {
  Code: [
    { required: true, message: '请输入合同编号', trigger: 'blur' }
  ],
  SupplierId: [
    { required: true, message: '请选择供应商', trigger: 'change' }
  ],
  ContractDate: [
    { required: true, message: '请选择合同日期', trigger: 'change' }
  ],
  Amount: [
    { required: true, message: '请输入合同金额', trigger: 'blur' }
  ],
  Status: [
    { required: true, message: '请选择状态', trigger: 'change' }
  ]
}

const formRef = ref(null)

// 获取合同列表
const getContractList = async () => {
  try {
    const response = await request.get('/api/contracts', {
      params: {
        keyword: searchForm.code || searchForm.supplier
      }
    })
    contractList.value = response
    total.value = response.length
  } catch (error) {
    console.error('获取合同列表失败:', error)
    ElMessage.error('获取合同列表失败')
  }
}

const handleSearch = () => {
  console.log('搜索条件:', searchForm)
  getContractList()
}

const resetForm = () => {
  searchForm.code = ''
  searchForm.supplier = ''
  getContractList()
}

const handleSizeChange = (size) => {
  pageSize.value = size
  getContractList()
}

const handleCurrentChange = (current) => {
  currentPage.value = current
  getContractList()
}

const handleAdd = () => {
  dialogType.value = 'add'
  // 重置表单
  Object.assign(form, {
    Id: '',
    Code: '',
    SupplierId: '',
    SupplierName: '',
    ContractDate: '',
    Amount: 0,
    Status: '0'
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
          await request.post('/api/contracts', addForm)
          ElMessage.success('新增成功')
        } else {
          await request.put(`/api/contracts/${form.Id}`, form)
          ElMessage.success('编辑成功')
        }
        dialogVisible.value = false
        getContractList()
      } catch (error) {
        console.error('提交失败:', error)
        ElMessage.error(error.message || (dialogType.value === 'add' ? '新增失败' : '编辑失败'))
      }
    }
  })
}

const handleDelete = (id) => {
  console.log('删除合同，ID:', id)
  ElMessageBox.confirm('确定要删除此合同吗？', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        console.log('用户确认删除合同，ID:', id)
        try {
          await request.delete(`/api/contracts/${id}`)
          ElMessage.success('删除成功')
          getContractList()
        } catch (error) {
          console.error('删除合同失败:', error)
          ElMessage.error('删除合同失败')
        }
      }).catch(() => {
        console.log('用户取消删除合同')
      })
}

// 初始化
onMounted(() => {
  getContractList()
})
</script>

<style scoped>
.contract-management-container {
  padding: 20px;
}
</style>