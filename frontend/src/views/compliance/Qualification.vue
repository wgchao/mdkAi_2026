<template>
  <div class="qualification-container">
    <h2>资质合规管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="供应商名称">
          <el-input v-model="searchForm.supplierName" placeholder="请输入供应商名称"></el-input>
        </el-form-item>
        <el-form-item label="资质类型">
          <el-select v-model="searchForm.qualificationType" placeholder="请选择资质类型">
            <el-option label="营业执照" value="business_license"></el-option>
            <el-option label="医疗器械经营许可证" value="medical_license"></el-option>
            <el-option label="产品注册证" value="product_cert"></el-option>
            <el-option label="其他资质" value="other"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="有效期">
          <el-date-picker
            v-model="searchForm.validityPeriod"
            type="daterange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            style="width: 240px"
          ></el-date-picker>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增资质</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="qualificationList" style="width: 100%">
        <el-table-column prop="id" label="资质ID" width="100"></el-table-column>
        <el-table-column prop="supplierName" label="供应商名称"></el-table-column>
        <el-table-column prop="qualificationType" label="资质类型" width="150">
          <template #default="scope">
            {{ getQualificationTypeText(scope.row.qualificationType) }}
          </template>
        </el-table-column>
        <el-table-column prop="qualificationNo" label="资质编号" width="180"></el-table-column>
        <el-table-column prop="issueDate" label="发证日期" width="150"></el-table-column>
        <el-table-column prop="expiryDate" label="过期日期" width="150"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="getQualificationStatusType(scope.row.status)">
              {{ getQualificationStatusText(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">查看</el-button>
            <el-button size="small" type="warning">更新</el-button>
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
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  supplierName: '',
  qualificationType: '',
  validityPeriod: []
})

const qualificationList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.supplierName = ''
  searchForm.qualificationType = ''
  searchForm.validityPeriod = []
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增资质')
}

const getQualificationTypeText = (type) => {
  const typeMap = {
    business_license: '营业执照',
    medical_license: '医疗器械经营许可证',
    product_cert: '产品注册证',
    other: '其他资质'
  }
  return typeMap[type] || type
}

const getQualificationStatusText = (status) => {
  const statusMap = {
    valid: '有效',
    expiring: '即将过期',
    expired: '已过期'
  }
  return statusMap[status] || status
}

const getQualificationStatusType = (status) => {
  const statusMap = {
    valid: 'success',
    expiring: 'warning',
    expired: 'danger'
  }
  return statusMap[status] || 'info'
}

// 模拟数据
qualificationList.value = [
  {
    id: 1,
    supplierName: '上海医疗器械有限公司',
    qualificationType: 'business_license',
    qualificationNo: '91310000XXXXXXXXXX',
    issueDate: '2023-01-01',
    expiryDate: '2028-01-01',
    status: 'valid'
  },
  {
    id: 2,
    supplierName: '北京医疗用品公司',
    qualificationType: 'medical_license',
    qualificationNo: '京械经营XXXXXXXXXX',
    issueDate: '2023-06-01',
    expiryDate: '2024-06-01',
    status: 'expiring'
  },
  {
    id: 3,
    supplierName: '广州医疗设备有限公司',
    qualificationType: 'product_cert',
    qualificationNo: '国械注准XXXXXXXXXX',
    issueDate: '2022-01-01',
    expiryDate: '2023-12-31',
    status: 'expired'
  }
]

total.value = qualificationList.value.length
</script>

<style scoped>
.qualification-container {
  padding: 20px;
}
</style>